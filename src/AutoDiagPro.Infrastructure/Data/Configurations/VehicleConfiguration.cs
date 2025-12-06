// File: AutoDiagPro.Infrastructure/Data/Configurations/VehicleConfiguration.cs

namespace AutoDiagPro.Infrastructure.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AutoDiagPro.Core.Entities;

/// <summary>
/// EF Core configuration for the Vehicle entity.
/// </summary>
public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    /// <summary>
    /// Configures the Vehicle entity.
    /// </summary>
    /// <param name="builder">Entity type builder.</param>
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Vin)
            .IsRequired()
            .HasMaxLength(17);

        builder.HasIndex(v => v.Vin)
            .IsUnique();

        builder.Property(v => v.Make)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(v => v.Model)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(v => v.LicensePlate)
            .HasMaxLength(20);

        builder.Property(v => v.EngineCode)
            .HasMaxLength(20);

        builder.Property(v => v.TransmissionType)
            .HasMaxLength(30);

        builder.Property(v => v.FuelType)
            .HasMaxLength(30);

        builder.Property(v => v.Color)
            .HasMaxLength(30);

        builder.Property(v => v.Notes)
            .HasMaxLength(1000);

        builder.HasOne(v => v.Customer)
            .WithMany(c => c.Vehicles)
            .HasForeignKey(v => v.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(v => v.DiagnosticSessions)
            .WithOne(s => s.Vehicle)
            .HasForeignKey(s => s.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(v => v.EcuInfos)
            .WithOne(e => e.Vehicle)
            .HasForeignKey(e => e.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
