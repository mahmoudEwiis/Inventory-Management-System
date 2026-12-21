using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _db;

    public CategoryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategorySummary>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // One SQL query: the count is worked out in the database, no products are loaded.
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategorySummary(c.Id, c.Name, c.Description, c.Products.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Categories.AnyAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> IsNameTakenAsync(string name, int? exceptCategoryId = null, CancellationToken cancellationToken = default)
    {
        // The column's collation is case-insensitive, so == matches "dairy" to "Dairy".
        return await _db.Categories.AnyAsync(
            c => c.Name == name && c.Id != exceptCategoryId,
            cancellationToken);
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await _db.Categories.AddAsync(category, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        var categoryFromDb = await _db.Categories.FindAsync([category.Id], cancellationToken);
        if (categoryFromDb is null)
        {
            return false;
        }

        categoryFromDb.Name = category.Name;
        categoryFromDb.Description = category.Description;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var categoryFromDb = await _db.Categories.FindAsync([id], cancellationToken);
        if (categoryFromDb is null)
        {
            return DeleteResult.NotFound;
        }

        // Checked here so the user gets a clear message instead of a foreign key error.
        if (await _db.Products.AnyAsync(p => p.CategoryId == id, cancellationToken))
        {
            return DeleteResult.InUse;
        }

        _db.Categories.Remove(categoryFromDb);
        await _db.SaveChangesAsync(cancellationToken);
        return DeleteResult.Deleted;
    }
}
