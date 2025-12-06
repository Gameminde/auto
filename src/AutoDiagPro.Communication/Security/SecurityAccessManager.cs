// File: AutoDiagPro.Communication/Security/SecurityAccessManager.cs

namespace AutoDiagPro.Communication.Security;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Exceptions;
using AutoDiagPro.Core.Constants;
using Microsoft.Extensions.Logging;

/// <summary>
/// Manages security access (seed/key) operations for UDS Service 0x27.
/// Coordinates with ISecurityProvider implementations for OEM-specific algorithms.
/// </summary>
public class SecurityAccessManager
{
    private readonly ISecurityProviderFactory _providerFactory;
    private readonly ILogger<SecurityAccessManager>? _logger;

    /// <summary>
    /// Gets or sets the maximum retry attempts for security access.
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Gets or sets the delay after a failed attempt in milliseconds.
    /// </summary>
    public int RetryDelayMs { get; set; } = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAccessManager"/> class.
    /// </summary>
    /// <param name="providerFactory">Security provider factory.</param>
    /// <param name="logger">Optional logger.</param>
    public SecurityAccessManager(
        ISecurityProviderFactory providerFactory,
        ILogger<SecurityAccessManager>? logger = null)
    {
        _providerFactory = providerFactory ?? throw new ArgumentNullException(nameof(providerFactory));
        _logger = logger;
    }

    /// <summary>
    /// Performs security access unlock.
    /// </summary>
    /// <param name="protocol">The diagnostic protocol to use.</param>
    /// <param name="securityLevel">Security access level (must be odd: 0x01, 0x03, 0x05, etc.).</param>
    /// <param name="oemIdentifier">OEM identifier for provider selection.</param>
    /// <param name="additionalParams">Optional additional parameters for key calculation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if security access was granted.</returns>
    public async Task<bool> UnlockAsync(
        IDiagnosticProtocol protocol,
        byte securityLevel,
        string oemIdentifier,
        byte[]? additionalParams = null,
        CancellationToken cancellationToken = default)
    {
        if (protocol == null)
            throw new ArgumentNullException(nameof(protocol));

        // Security level must be odd (request seed)
        if ((securityLevel & 0x01) == 0)
        {
            throw new ArgumentException("Security level must be odd (seed request)", nameof(securityLevel));
        }

        // Get the security provider for this OEM
        var provider = _providerFactory.GetProvider(oemIdentifier);
        if (provider == null)
        {
            throw new SecurityAccessException(
                $"No security provider found for OEM: {oemIdentifier}",
                securityLevel);
        }

        if (!provider.SupportsLevel(securityLevel))
        {
            throw new SecurityAccessException(
                $"Security level 0x{securityLevel:X2} not supported by provider",
                securityLevel);
        }

        _logger?.LogInformation("Starting security access unlock for level 0x{Level:X2} OEM: {Oem}",
            securityLevel, oemIdentifier);

        for (int attempt = 0; attempt < MaxRetries; attempt++)
        {
            try
            {
                // Step 1: Request seed
                var seedRequest = new byte[] { UdsServiceIds.SecurityAccess, securityLevel };
                var seedResponse = await protocol.SendRequestAsync(seedRequest, cancellationToken);

                // Validate response
                if (seedResponse.Length < 2 ||
                    seedResponse[0] != (UdsServiceIds.SecurityAccess + 0x40))
                {
                    throw new SecurityAccessException("Invalid seed response", securityLevel);
                }

                // Extract seed (skip SID and subfunc)
                var seed = new byte[seedResponse.Length - 2];
                Array.Copy(seedResponse, 2, seed, 0, seed.Length);

                _logger?.LogDebug("Received seed: {Seed}", BitConverter.ToString(seed));

                // Check for zero seed (already unlocked)
                if (seed.All(b => b == 0))
                {
                    _logger?.LogInformation("Security already unlocked (zero seed)");
                    return true;
                }

                // Validate seed
                if (!provider.ValidateSeed(seed))
                {
                    throw new SecurityAccessException("Invalid seed format", securityLevel);
                }

                // Step 2: Calculate key
                var key = provider.CalculateKey(seed, securityLevel, additionalParams);

                _logger?.LogDebug("Calculated key: {Key}", BitConverter.ToString(key));

                // Step 3: Send key (security level + 1)
                var keyRequest = new byte[2 + key.Length];
                keyRequest[0] = UdsServiceIds.SecurityAccess;
                keyRequest[1] = (byte)(securityLevel + 1);
                Array.Copy(key, 0, keyRequest, 2, key.Length);

                var keyResponse = await protocol.SendRequestAsync(keyRequest, cancellationToken);

                // Check for positive response
                if (keyResponse.Length >= 2 &&
                    keyResponse[0] == (UdsServiceIds.SecurityAccess + 0x40) &&
                    keyResponse[1] == (securityLevel + 1))
                {
                    _logger?.LogInformation("Security access granted for level 0x{Level:X2}", securityLevel);
                    return true;
                }

                throw new SecurityAccessException("Unexpected key response", securityLevel);
            }
            catch (ProtocolException ex) when (ex.NegativeResponseCode.HasValue)
            {
                var nrc = ex.NegativeResponseCode.Value;

                switch (nrc)
                {
                    case NrcCodes.InvalidKey:
                        _logger?.LogWarning("Invalid key attempt {Attempt}/{Max}",
                            attempt + 1, MaxRetries);

                        if (attempt < MaxRetries - 1)
                        {
                            await Task.Delay(RetryDelayMs, cancellationToken);
                        }
                        break;

                    case NrcCodes.ExceededNumberOfAttempts:
                        _logger?.LogError("Exceeded maximum security access attempts - ECU locked");
                        throw new SecurityAccessException(
                            "ECU is locked due to too many failed attempts",
                            securityLevel,
                            nrc,
                            ex);

                    case NrcCodes.RequiredTimeDelayNotExpired:
                        _logger?.LogWarning("Time delay required, waiting...");
                        await Task.Delay(10000, cancellationToken); // Wait 10 seconds
                        break;

                    default:
                        throw new SecurityAccessException(
                            $"Security access failed: {ex.NrcDescription}",
                            securityLevel,
                            nrc,
                            ex);
                }
            }
        }

        throw new SecurityAccessException(
            "Security access failed after maximum retries",
            securityLevel);
    }
}

/// <summary>
/// Generic security provider with placeholder algorithm.
/// For development/testing only - real OEM algorithms must be obtained legally.
/// </summary>
public class GenericSecurityProvider : ISecurityProvider
{
    /// <inheritdoc/>
    public string OemIdentifier => "Generic";

    /// <inheritdoc/>
    public IReadOnlyCollection<byte> SupportedLevels { get; } = new byte[] { 0x01, 0x03, 0x05, 0x11, 0x27 };

    /// <inheritdoc/>
    public byte[] CalculateKey(byte[] seed, byte securityLevel, byte[]? additionalParams = null)
    {
        if (seed == null || seed.Length == 0)
        {
            throw new ArgumentException("Seed cannot be null or empty", nameof(seed));
        }

        // WARNING: This is a PLACEHOLDER algorithm for testing only!
        // Real OEM algorithms are proprietary and must be obtained through legal means.
        
        // Simple XOR-based placeholder
        var key = new byte[seed.Length];
        byte xorValue = (byte)(securityLevel ^ 0x55);

        for (int i = 0; i < seed.Length; i++)
        {
            key[i] = (byte)(seed[i] ^ xorValue);
            xorValue = (byte)((xorValue + seed[i]) & 0xFF);
        }

        return key;
    }

    /// <inheritdoc/>
    public bool ValidateSeed(byte[] seed)
    {
        // Accept any non-empty seed
        return seed != null && seed.Length > 0;
    }

    /// <inheritdoc/>
    public bool SupportsLevel(byte securityLevel)
    {
        return SupportedLevels.Contains(securityLevel);
    }
}

/// <summary>
/// Default security provider factory.
/// </summary>
public class SecurityProviderFactory : ISecurityProviderFactory
{
    private readonly Dictionary<string, ISecurityProvider> _providers = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityProviderFactory"/> class.
    /// </summary>
    public SecurityProviderFactory()
    {
        // Register the generic provider by default
        RegisterProvider(new GenericSecurityProvider());
    }

    /// <inheritdoc/>
    public ISecurityProvider? GetProvider(string oemIdentifier)
    {
        if (string.IsNullOrEmpty(oemIdentifier))
        {
            oemIdentifier = "Generic";
        }

        return _providers.TryGetValue(oemIdentifier, out var provider) ? provider : null;
    }

    /// <inheritdoc/>
    public void RegisterProvider(ISecurityProvider provider)
    {
        if (provider == null)
            throw new ArgumentNullException(nameof(provider));

        _providers[provider.OemIdentifier] = provider;
    }

    /// <inheritdoc/>
    public IReadOnlyCollection<string> GetRegisteredOems()
    {
        return _providers.Keys.ToList();
    }
}
