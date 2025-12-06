// File: AutoDiagPro.Infrastructure/Data/AutoDiagDbContext.cs

namespace AutoDiagPro.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using AutoDiagPro.Core.Entities;

/// <summary>
/// Entity Framework Core database context for AutoDiag Pro.
/// Uses SQLite for local data storage.
/// </summary>
public class AutoDiagDbContext : DbContext
{
    /// <summary>
    /// Gets or sets the customers.
    /// </summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>
    /// Gets or sets the vehicles.
    /// </summary>
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    /// <summary>
    /// Gets or sets the diagnostic sessions.
    /// </summary>
    public DbSet<DiagnosticSession> DiagnosticSessions => Set<DiagnosticSession>();

    /// <summary>
    /// Gets or sets the DTC records.
    /// </summary>
    public DbSet<DtcRecord> DtcRecords => Set<DtcRecord>();

    /// <summary>
    /// Gets or sets the live data snapshots.
    /// </summary>
    public DbSet<LiveDataSnapshot> LiveDataSnapshots => Set<LiveDataSnapshot>();

    /// <summary>
    /// Gets or sets the ECU information records.
    /// </summary>
    public DbSet<EcuInfo> EcuInfos => Set<EcuInfo>();

    /// <summary>
    /// Initializes a new instance of the <see cref="AutoDiagDbContext"/> class.
    /// </summary>
    /// <param name="options">Database context options.</param>
    public AutoDiagDbContext(DbContextOptions<AutoDiagDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Configures the model.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutoDiagDbContext).Assembly);
    }

    /// <summary>
    /// Saves changes and updates timestamps.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Number of affected rows.</returns>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Saves changes and updates timestamps.
    /// </summary>
    /// <returns>Number of affected rows.</returns>
    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    private void UpdateTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<Vehicle>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Customer>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}
