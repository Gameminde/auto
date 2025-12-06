// File: AutoDiagPro.Core/Entities/Customer.cs

namespace AutoDiagPro.Core.Entities;

/// <summary>
/// Represents a customer in the diagnostic system.
/// </summary>
public class Customer
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the phone number.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the street address.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Gets or sets the state/province.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// Gets or sets the postal/zip code.
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Gets or sets the country.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the company name (for commercial customers).
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// Gets or sets additional notes.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the collection of vehicles owned by this customer.
    /// </summary>
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

    /// <summary>
    /// Gets or sets when the record was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets when the record was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Gets the full name of the customer.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Gets the display name (company name if available, otherwise full name).
    /// </summary>
    public string DisplayName => !string.IsNullOrWhiteSpace(CompanyName)
        ? CompanyName
        : FullName;

    /// <summary>
    /// Gets the formatted address.
    /// </summary>
    public string? FormattedAddress
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Address))
                parts.Add(Address);

            var cityStateZip = string.Join(", ",
                new[] { City, State, PostalCode }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));

            if (!string.IsNullOrWhiteSpace(cityStateZip))
                parts.Add(cityStateZip);

            if (!string.IsNullOrWhiteSpace(Country))
                parts.Add(Country);

            return parts.Count > 0 ? string.Join(Environment.NewLine, parts) : null;
        }
    }
}
