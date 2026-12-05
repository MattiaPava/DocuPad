namespace Shared.Infrastructure.Data.Repositories;

/// <summary>
/// Base repository interface for data access operations
/// </summary>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Add an entity to the repository
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Update an entity in the repository
    /// </summary>
    Task UpdateAsync(T entity);

    /// <summary>
    /// Delete an entity from the repository
    /// </summary>
    Task DeleteAsync(T entity);

    /// <summary>
    /// Get an entity by its ID
    /// </summary>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Get all entities
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Save changes to the data store
    /// </summary>
    Task SaveChangesAsync();
}
