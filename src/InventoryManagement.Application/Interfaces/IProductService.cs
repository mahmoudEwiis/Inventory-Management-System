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

    /// <summary>Adds the product; a starting quantity is recorded as its first stock movement.</summary>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Saves everything except the quantity, which only <see cref="IStockService"/> changes.</summary>
    /// <returns>False if no product has this id.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// True if another product already uses this SKU.
    /// Pass the product's own id when editing, so it doesn't count itself.
    /// </summary>
    Task<bool> IsSkuTakenAsync(string sku, int? exceptProductId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// A free SKU made from the category and product names, e.g. "MEA-BRE-001" for
    /// Chicken Breast in Meat. Only a suggestion: nothing is reserved.
    /// </summary>
    /// <param name="exceptProductId">When editing: the product's own code doesn't count as used.</param>
    Task<string> SuggestSkuAsync(string categoryName, string productName, int? exceptProductId = null, CancellationToken cancellationToken = default);

    /// <summary>Deletes the product. Its stock history stays.</summary>
    /// <returns>False if no product has this id.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
