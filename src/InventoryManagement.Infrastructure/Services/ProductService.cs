using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _db;

    public ProductService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking: read-only list, EF Core does not need to watch these objects for changes.
        return await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _db.Products.AddAsync(product, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var productFromDb = await _db.Products.FindAsync([product.Id], cancellationToken);
        if (productFromDb is null)
        {
            return false;
        }

        // Copy field by field (like the Edit page in BookListRazor),
        // so only the fields the form edits are changed.
        productFromDb.Name = product.Name;
        productFromDb.Sku = product.Sku;
        productFromDb.CategoryId = product.CategoryId;
        productFromDb.Quantity = product.Quantity;
        productFromDb.MinStock = product.MinStock;
        productFromDb.Price = product.Price;
        productFromDb.Unit = product.Unit;
        productFromDb.SupplierId = product.SupplierId;
        productFromDb.ImageUrl = product.ImageUrl;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> IsSkuTakenAsync(string sku, int? exceptProductId = null, CancellationToken cancellationToken = default)
    {
        return await _db.Products.AnyAsync(
            p => p.Sku == sku && p.Id != exceptProductId,
            cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var productFromDb = await _db.Products.FindAsync([id], cancellationToken);
        if (productFromDb is null)
        {
            return false;
        }

        _db.Products.Remove(productFromDb);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
