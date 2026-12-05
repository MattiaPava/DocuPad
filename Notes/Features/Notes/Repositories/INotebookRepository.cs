namespace Features.Notes.Repositories;

using Features.Notes.Models;
using Shared.Infrastructure.Data.Repositories;

/// <summary>
/// Repository interface for Notebook persistence operations
/// </summary>
public interface INotebookRepository : IRepository<Notebook>
{
    /// <summary>
    /// Get all notebooks for a user
    /// </summary>
    Task<IEnumerable<Notebook>> GetUserNotebooksAsync(Guid userId);

    /// <summary>
    /// Get default notebook for user
    /// </summary>
    Task<Notebook?> GetDefaultNotebookAsync(Guid userId);

    /// <summary>
    /// Check if notebook name exists for user
    /// </summary>
    Task<bool> NotebookNameExistsAsync(Guid userId, string name, Guid? excludeId = null);

    /// <summary>
    /// Get notebooks ordered by display order
    /// </summary>
    Task<IEnumerable<Notebook>> GetOrderedNotebooksAsync(Guid userId);
}
