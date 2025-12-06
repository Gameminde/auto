// File: AutoDiagPro.Core/Interfaces/ISecurityProvider.cs

namespace AutoDiagPro.Core.Interfaces;

/// <summary>
/// Interface for security access providers.
/// Handles seed/key calculation for UDS Security Access (0x27).
/// </summary>
public interface ISecurityProvider
{
    /// <summary>
    /// Gets the OEM identifier this provider supports.
    /// </summary>
    string OemIdentifier { get; }

    /// <summary>
    /// Gets the supported security access levels.
    /// </summary>
    IReadOnlyCollection<byte> SupportedLevels { get; }

    /// <summary>
    /// Calculates the key from the given seed.
    /// </summary>
    /// <param name="seed">The seed received from the ECU.</param>
    /// <param name="securityLevel">The security access level.</param>
    /// <param name="additionalParams">Optional additional parameters (e.g., ECU-specific data).</param>
    /// <returns>The calculated key.</returns>
    byte[] CalculateKey(byte[] seed, byte securityLevel, byte[]? additionalParams = null);

    /// <summary>
    /// Validates if the seed format is correct.
    /// </summary>
    /// <param name="seed">The seed to validate.</param>
    /// <returns>True if the seed format is valid.</returns>
    bool ValidateSeed(byte[] seed);

    /// <summary>
    /// Checks if this provider supports the specified security level.
    /// </summary>
    /// <param name="securityLevel">The security level to check.</param>
    /// <returns>True if the level is supported.</returns>
    bool SupportsLevel(byte securityLevel);
}

/// <summary>
/// Interface for security provider factory.
/// Creates appropriate security providers based on OEM identification.
/// </summary>
public interface ISecurityProviderFactory
{
    /// <summary>
    /// Gets a security provider for the specified OEM.
    /// </summary>
    /// <param name="oemIdentifier">The OEM identifier.</param>
    /// <returns>The security provider, or null if not found.</returns>
    ISecurityProvider? GetProvider(string oemIdentifier);

    /// <summary>
    /// Registers a security provider.
    /// </summary>
    /// <param name="provider">The provider to register.</param>
    void RegisterProvider(ISecurityProvider provider);

    /// <summary>
    /// Gets all registered OEM identifiers.
    /// </summary>
    /// <returns>Collection of OEM identifiers.</returns>
    IReadOnlyCollection<string> GetRegisteredOems();
}
