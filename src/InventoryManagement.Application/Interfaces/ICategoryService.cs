using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces;

public interface ICategoryService
{
    /// <summary>All categories, by name, each with its product count.</summary>
    Task<IReadOnlyList<CategorySummary>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The category, or null if no category has this id.</returns>
    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>True if another category already has this name (case-insensitive).</summary>
    Task<bool> IsNameTakenAsync(string name, int? exceptCategoryId = null, CancellationToken cancellationToken = default);

    Task AddAsync(Category category, CancellationToken cancellationToken = default);

    /// <returns>False if no category has this id.</returns>
    Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken = default);

    /// <summary>Refuses (InUse) while any product is in the category.</summary>
    Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
