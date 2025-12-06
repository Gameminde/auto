// File: AutoDiagPro.Core/Interfaces/IRepository.cs

namespace AutoDiagPro.Core.Interfaces;

/// <summary>
/// Generic repository interface for data access operations.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <typeparam name="TKey">The primary key type.</typeparam>
public interface IRepository<TEntity, TKey> where TEntity : class
{
    /// <summary>
    /// Gets an entity by its primary key.
    /// </summary>
    /// <param name="id">The primary key.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity if found, null otherwise.</returns>
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all entities.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of all entities.</returns>
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new entity.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The added entity.</returns>
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an entity.
    /// </summary>
    /// <param name="entity">The entity to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an entity by its primary key.
    /// </summary>
    /// <param name="id">The primary key of the entity to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task DeleteByIdAsync(TKey id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if an entity with the specified key exists.
    /// </summary>
    /// <param name="id">The primary key.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the entity exists.</returns>
    Task<bool> ExistsAsync(TKey id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the count of all entities.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The count of entities.</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Vehicle-specific repository interface.
/// </summary>
public interface IVehicleRepository : IRepository<Entities.Vehicle, Guid>
{
    /// <summary>
    /// Gets a vehicle by its VIN.
    /// </summary>
    /// <param name="vin">The Vehicle Identification Number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vehicle if found.</returns>
    Task<Entities.Vehicle?> GetByVinAsync(string vin, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets vehicles by customer.
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of vehicles owned by the customer.</returns>
    Task<IReadOnlyList<Entities.Vehicle>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches vehicles by make, model, or VIN.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Matching vehicles.</returns>
    Task<IReadOnlyList<Entities.Vehicle>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}

/// <summary>
/// Customer-specific repository interface.
/// </summary>
public interface ICustomerRepository : IRepository<Entities.Customer, Guid>
{
    /// <summary>
    /// Searches customers by name, email, or phone.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Matching customers.</returns>
    Task<IReadOnlyList<Entities.Customer>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a customer by email.
    /// </summary>
    /// <param name="email">The email address.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The customer if found.</returns>
    Task<Entities.Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}

/// <summary>
/// Diagnostic session repository interface.
/// </summary>
public interface IDiagnosticSessionRepository : IRepository<Entities.DiagnosticSession, Guid>
{
    /// <summary>
    /// Gets diagnostic sessions for a vehicle.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of diagnostic sessions.</returns>
    Task<IReadOnlyList<Entities.DiagnosticSession>> GetByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets recent diagnostic sessions.
    /// </summary>
    /// <param name="count">Number of sessions to retrieve.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Recent diagnostic sessions.</returns>
    Task<IReadOnlyList<Entities.DiagnosticSession>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default);
}
