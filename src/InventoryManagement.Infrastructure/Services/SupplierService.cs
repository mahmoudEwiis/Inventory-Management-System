using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Services;

public class SupplierService : ISupplierService
{
    private readonly ApplicationDbContext _db;

    public SupplierService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<SupplierSummary>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // One SQL query: the count is worked out in the database, no products are loaded.
        return await _db.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SupplierSummary(s.Id, s.Name, s.ContactName, s.Email, s.Phone, s.Products.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Suppliers.AnyAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<bool> IsNameTakenAsync(string name, int? exceptSupplierId = null, CancellationToken cancellationToken = default)
    {
        // The column's collation is case-insensitive, so == matches "fresh farms co." to "Fresh Farms Co.".
        return await _db.Suppliers.AnyAsync(
            s => s.Name == name && s.Id != exceptSupplierId,
            cancellationToken);
    }

    public async Task AddAsync(Supplier supplier, CancellationToken cancellationToken = default)
    {
        await _db.Suppliers.AddAsync(supplier, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Supplier supplier, CancellationToken cancellationToken = default)
    {
        var supplierFromDb = await _db.Suppliers.FindAsync([supplier.Id], cancellationToken);
        if (supplierFromDb is null)
        {
            return false;
        }

        supplierFromDb.Name = supplier.Name;
        supplierFromDb.ContactName = supplier.ContactName;
        supplierFromDb.Email = supplier.Email;
        supplierFromDb.Phone = supplier.Phone;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var supplierFromDb = await _db.Suppliers.FindAsync([id], cancellationToken);
        if (supplierFromDb is null)
        {
            return DeleteResult.NotFound;
        }

        // Checked here so the user gets a clear message instead of a foreign key error.
        if (await _db.Products.AnyAsync(p => p.SupplierId == id, cancellationToken))
        {
            return DeleteResult.InUse;
        }

        _db.Suppliers.Remove(supplierFromDb);
        await _db.SaveChangesAsync(cancellationToken);
        return DeleteResult.Deleted;
    }
}
