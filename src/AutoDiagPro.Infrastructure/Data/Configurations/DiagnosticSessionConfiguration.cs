// File: AutoDiagPro.Infrastructure/Data/Configurations/DiagnosticSessionConfiguration.cs

namespace AutoDiagPro.Infrastructure.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AutoDiagPro.Core.Entities;

/// <summary>
/// EF Core configuration for the DiagnosticSession entity.
/// </summary>
public class DiagnosticSessionConfiguration : IEntityTypeConfiguration<DiagnosticSession>
{
    /// <summary>
    /// Configures the DiagnosticSession entity.
    /// </summary>
    /// <param name="builder">Entity type builder.</param>
    public void Configure(EntityTypeBuilder<DiagnosticSession> builder)
    {
        builder.ToTable("DiagnosticSessions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.ProtocolUsed)
            .HasMaxLength(50);

        builder.Property(s => s.VciDevice)
            .HasMaxLength(100);

        builder.Property(s => s.TechnicianName)
            .HasMaxLength(100);

        builder.Property(s => s.Notes)
            .HasMaxLength(2000);

        builder.HasIndex(s => s.StartTime);

        builder.HasIndex(s => s.VehicleId);

        builder.HasMany(s => s.DtcRecords)
            .WithOne(d => d.DiagnosticSession)
            .HasForeignKey(d => d.DiagnosticSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.LiveDataSnapshots)
            .WithOne(l => l.DiagnosticSession)
            .HasForeignKey(l => l.DiagnosticSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Computed properties not stored
        builder.Ignore(s => s.Duration);
        builder.Ignore(s => s.IsInProgress);
        builder.Ignore(s => s.DtcCount);
    }
}

/// <summary>
/// EF Core configuration for the DtcRecord entity.
/// </summary>
public class DtcRecordConfiguration : IEntityTypeConfiguration<DtcRecord>
{
    /// <summary>
    /// Configures the DtcRecord entity.
    /// </summary>
    /// <param name="builder">Entity type builder.</param>
    public void Configure(EntityTypeBuilder<DtcRecord> builder)
    {
        builder.ToTable("DtcRecords");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.DtcCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasIndex(d => d.DtcCode);

        builder.Property(d => d.Description)
            .HasMaxLength(500);

        builder.Property(d => d.EcuAddress)
            .HasMaxLength(20);

        builder.Property(d => d.EcuName)
            .HasMaxLength(100);

        builder.Ignore(d => d.Type);
        builder.Ignore(d => d.IsGenericObd2);
    }
}

/// <summary>
/// EF Core configuration for the EcuInfo entity.
/// </summary>
public class EcuInfoConfiguration : IEntityTypeConfiguration<EcuInfo>
{
    /// <summary>
    /// Configures the EcuInfo entity.
    /// </summary>
    /// <param name="builder">Entity type builder.</param>
    public void Configure(EntityTypeBuilder<EcuInfo> builder)
    {
        builder.ToTable("EcuInfos");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.PartNumber)
            .HasMaxLength(50);

        builder.Property(e => e.HardwareVersion)
            .HasMaxLength(50);

        builder.Property(e => e.SoftwareVersion)
            .HasMaxLength(50);

        builder.Property(e => e.Manufacturer)
            .HasMaxLength(100);

        builder.Property(e => e.SerialNumber)
            .HasMaxLength(50);

        builder.HasIndex(e => new { e.VehicleId, e.Address })
            .IsUnique();

        builder.Ignore(e => e.AddressHex);
        builder.Ignore(e => e.DisplayName);
    }
}

/// <summary>
/// EF Core configuration for the LiveDataSnapshot entity.
/// </summary>
public class LiveDataSnapshotConfiguration : IEntityTypeConfiguration<LiveDataSnapshot>
{
    /// <summary>
    /// Configures the LiveDataSnapshot entity.
    /// </summary>
    /// <param name="builder">Entity type builder.</param>
    public void Configure(EntityTypeBuilder<LiveDataSnapshot> builder)
    {
        builder.ToTable("LiveDataSnapshots");

        builder.HasKey(l => l.Id);

        builder.HasIndex(l => l.Timestamp);

        builder.Property(l => l.ParameterName)
            .HasMaxLength(100);

        builder.Property(l => l.DecodedValue)
            .HasMaxLength(100);

        builder.Property(l => l.Unit)
            .HasMaxLength(20);
    }
}
