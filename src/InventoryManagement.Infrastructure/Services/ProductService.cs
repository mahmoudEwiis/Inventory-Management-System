using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ProductService(ApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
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

        // The history starts with the quantity the product was added with.
        if (product.Quantity > 0)
        {
            _db.StockMovements.Add(new StockMovement
            {
                Product = product,
                ProductName = product.Name,
                ProductSku = product.Sku,
                Reason = StockReason.Opening,
                Change = product.Quantity,
                BalanceAfter = product.Quantity,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _currentUser.Name
            });
        }

        // One SaveChanges: both rows are saved, or neither.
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
        // so only the fields the form edits are changed. Not Quantity: that takes a
        // stock movement (IStockService).
        productFromDb.Name = product.Name;
        productFromDb.Sku = product.Sku;
        productFromDb.CategoryId = product.CategoryId;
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
