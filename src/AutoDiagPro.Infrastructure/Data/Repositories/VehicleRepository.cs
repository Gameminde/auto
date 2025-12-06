// File: AutoDiagPro.Infrastructure/Data/Repositories/VehicleRepository.cs

namespace AutoDiagPro.Infrastructure.Data.Repositories;

using Microsoft.EntityFrameworkCore;
using AutoDiagPro.Core.Entities;
using AutoDiagPro.Core.Interfaces;

/// <summary>
/// Repository implementation for Vehicle entities.
/// </summary>
public class VehicleRepository : IVehicleRepository
{
    private readonly AutoDiagDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="VehicleRepository"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public VehicleRepository(AutoDiagDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Include(v => v.Customer)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Vehicle>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Include(v => v.Customer)
            .OrderByDescending(v => v.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Vehicle> AddAsync(Vehicle entity, CancellationToken cancellationToken = default)
    {
        entity.Id = Guid.NewGuid();
        _context.Vehicles.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Vehicle entity, CancellationToken cancellationToken = default)
    {
        _context.Vehicles.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Vehicle entity, CancellationToken cancellationToken = default)
    {
        _context.Vehicles.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Vehicles.FindAsync(new object[] { id }, cancellationToken);
        if (entity != null)
        {
            _context.Vehicles.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles.AnyAsync(v => v.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles.CountAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Vehicle?> GetByVinAsync(string vin, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Include(v => v.Customer)
            .FirstOrDefaultAsync(v => v.Vin == vin, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Vehicle>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Where(v => v.CustomerId == customerId)
            .OrderByDescending(v => v.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Vehicle>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var term = searchTerm.ToLower();

        return await _context.Vehicles
            .Include(v => v.Customer)
            .Where(v =>
                v.Vin.ToLower().Contains(term) ||
                v.Make.ToLower().Contains(term) ||
                v.Model.ToLower().Contains(term) ||
                (v.LicensePlate != null && v.LicensePlate.ToLower().Contains(term)))
            .OrderByDescending(v => v.UpdatedAt)
            .Take(50)
            .ToListAsync(cancellationToken);
    }
}

/// <summary>
/// Repository implementation for Customer entities.
/// </summary>
public class CustomerRepository : ICustomerRepository
{
    private readonly AutoDiagDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomerRepository"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public CustomerRepository(AutoDiagDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .Include(c => c.Vehicles)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Customer> AddAsync(Customer entity, CancellationToken cancellationToken = default)
    {
        entity.Id = Guid.NewGuid();
        _context.Customers.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(Customer entity, CancellationToken cancellationToken = default)
    {
        _context.Customers.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Customer entity, CancellationToken cancellationToken = default)
    {
        _context.Customers.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Customers.FindAsync(new object[] { id }, cancellationToken);
        if (entity != null)
        {
            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Customers.AnyAsync(c => c.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Customers.CountAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Customer>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var term = searchTerm.ToLower();

        return await _context.Customers
            .Where(c =>
                c.FirstName.ToLower().Contains(term) ||
                c.LastName.ToLower().Contains(term) ||
                (c.Email != null && c.Email.ToLower().Contains(term)) ||
                (c.Phone != null && c.Phone.Contains(term)) ||
                (c.CompanyName != null && c.CompanyName.ToLower().Contains(term)))
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Take(50)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == email, cancellationToken);
    }
}

/// <summary>
/// Repository implementation for DiagnosticSession entities.
/// </summary>
public class DiagnosticSessionRepository : IDiagnosticSessionRepository
{
    private readonly AutoDiagDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="DiagnosticSessionRepository"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public DiagnosticSessionRepository(AutoDiagDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<DiagnosticSession?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.DiagnosticSessions
            .Include(s => s.Vehicle)
            .Include(s => s.DtcRecords)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<DiagnosticSession>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.DiagnosticSessions
            .Include(s => s.Vehicle)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<DiagnosticSession> AddAsync(DiagnosticSession entity, CancellationToken cancellationToken = default)
    {
        entity.Id = Guid.NewGuid();
        _context.DiagnosticSessions.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc/>
    public async Task UpdateAsync(DiagnosticSession entity, CancellationToken cancellationToken = default)
    {
        _context.DiagnosticSessions.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(DiagnosticSession entity, CancellationToken cancellationToken = default)
    {
        _context.DiagnosticSessions.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.DiagnosticSessions.FindAsync(new object[] { id }, cancellationToken);
        if (entity != null)
        {
            _context.DiagnosticSessions.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.DiagnosticSessions.AnyAsync(s => s.Id == id, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.DiagnosticSessions.CountAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<DiagnosticSession>> GetByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken = default)
    {
        return await _context.DiagnosticSessions
            .Include(s => s.DtcRecords)
            .Where(s => s.VehicleId == vehicleId)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<DiagnosticSession>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        return await _context.DiagnosticSessions
            .Include(s => s.Vehicle)
            .Include(s => s.DtcRecords)
            .OrderByDescending(s => s.StartTime)
            .Take(count)
            .ToListAsync(cancellationToken);
    }
}
