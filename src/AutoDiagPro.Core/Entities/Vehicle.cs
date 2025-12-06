// File: AutoDiagPro.Core/Entities/Vehicle.cs

namespace AutoDiagPro.Core.Entities;

/// <summary>
/// Represents a vehicle in the diagnostic system.
/// </summary>
public class Vehicle
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the Vehicle Identification Number (VIN).
    /// </summary>
    public string Vin { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the vehicle manufacturer.
    /// </summary>
    public string Make { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the vehicle model.
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the model year.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Gets or sets the license plate number.
    /// </summary>
    public string? LicensePlate { get; set; }

    /// <summary>
    /// Gets or sets the current mileage/odometer reading.
    /// </summary>
    public int? Mileage { get; set; }

    /// <summary>
    /// Gets or sets the engine code.
    /// </summary>
    public string? EngineCode { get; set; }

    /// <summary>
    /// Gets or sets the transmission type (Automatic, Manual, CVT, etc.).
    /// </summary>
    public string? TransmissionType { get; set; }

    /// <summary>
    /// Gets or sets the fuel type (Gasoline, Diesel, Electric, Hybrid, etc.).
    /// </summary>
    public string? FuelType { get; set; }

    /// <summary>
    /// Gets or sets additional notes about the vehicle.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the color.
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// Gets or sets the engine displacement in liters.
    /// </summary>
    public decimal? EngineDisplacement { get; set; }

    /// <summary>
    /// Gets or sets the owner customer identifier.
    /// </summary>
    public Guid? CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the owner customer.
    /// </summary>
    public Customer? Customer { get; set; }

    /// <summary>
    /// Gets or sets the collection of diagnostic sessions.
    /// </summary>
    public ICollection<DiagnosticSession> DiagnosticSessions { get; set; } = new List<DiagnosticSession>();

    /// <summary>
    /// Gets or sets the collection of ECU information.
    /// </summary>
    public ICollection<EcuInfo> EcuInfos { get; set; } = new List<EcuInfo>();

    /// <summary>
    /// Gets or sets when the record was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets when the record was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Gets the display name for the vehicle.
    /// </summary>
    public string DisplayName => $"{Year} {Make} {Model}";

    /// <summary>
    /// Validates the VIN format according to ISO 3779.
    /// </summary>
    /// <returns>True if VIN is valid.</returns>
    public bool IsVinValid()
    {
        if (string.IsNullOrWhiteSpace(Vin) || Vin.Length != 17)
        {
            return false;
        }

        // VIN cannot contain I, O, Q
        if (Vin.Any(c => c is 'I' or 'O' or 'Q'))
        {
            return false;
        }

        // Check for valid characters (alphanumeric except I, O, Q)
        return Vin.All(c => char.IsLetterOrDigit(c));
    }

    /// <summary>
    /// Decodes the World Manufacturer Identifier (WMI) from the VIN.
    /// </summary>
    /// <returns>The 3-character WMI.</returns>
    public string? GetWmi()
    {
        if (string.IsNullOrWhiteSpace(Vin) || Vin.Length < 3)
        {
            return null;
        }

        return Vin[..3];
    }

    /// <summary>
    /// Gets the model year from the VIN (10th character).
    /// </summary>
    /// <returns>The model year, or null if cannot be determined.</returns>
    public int? GetYearFromVin()
    {
        if (string.IsNullOrWhiteSpace(Vin) || Vin.Length < 10)
        {
            return null;
        }

        var yearChar = Vin[9];
        return yearChar switch
        {
            // 2001-2009 use digits 1-9
            '1' => 2001,
            '2' => 2002,
            '3' => 2003,
            '4' => 2004,
            '5' => 2005,
            '6' => 2006,
            '7' => 2007,
            '8' => 2008,
            '9' => 2009,
            // 2010+ use letters (skip I, O, Q, U, Z)
            'A' => 2010,
            'B' => 2011,
            'C' => 2012,
            'D' => 2013,
            'E' => 2014,
            'F' => 2015,
            'G' => 2016,
            'H' => 2017,
            'J' => 2018,
            'K' => 2019,
            'L' => 2020,
            'M' => 2021,
            'N' => 2022,
            'P' => 2023,
            'R' => 2024,
            'S' => 2025,
            'T' => 2026,
            'V' => 2027,
            'W' => 2028,
            'X' => 2029,
            'Y' => 2030,
            _ => null
        };
    }
}
