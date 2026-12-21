using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces;

/// <summary>
/// Everything the UI can do with products. The Web layer depends on this
/// interface only; the EF Core implementation lives in Infrastructure.
/// </summary>
public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The product, or null if no product has this id.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <returns>False if no product has this id.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// True if another product already uses this SKU.
    /// Pass the product's own id when editing, so it doesn't count itself.
    /// </summary>
    Task<bool> IsSkuTakenAsync(string sku, int? exceptProductId = null, CancellationToken cancellationToken = default);

    /// <returns>False if no product has this id.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
