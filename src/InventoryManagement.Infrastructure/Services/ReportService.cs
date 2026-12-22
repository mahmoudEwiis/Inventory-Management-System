using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _db;

    public ReportService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<InventoryReport> GetInventoryReportAsync(
        int? categoryId = null,
        int? supplierId = null,
        CancellationToken cancellationToken = default)
    {
        // Loaded into memory and grouped here, so "low stock" uses Product.Status,
        // the one rule in the Domain, instead of repeating it in SQL.
        var products = await _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Where(p => categoryId == null || p.CategoryId == categoryId)
            .Where(p => supplierId == null || p.SupplierId == supplierId)
            .ToListAsync(cancellationToken);

        // With a filter: only the suppliers of the products it left.
        var isFiltered = categoryId is not null || supplierId is not null;
        var supplierCount = isFiltered
            ? products.Select(p => p.SupplierId).Distinct().Count()
            : await _db.Suppliers.CountAsync(cancellationToken);

        var totalValue = products.Sum(p => p.Quantity * p.Price);

        // Every category, also those with no products yet (they show as $0),
        // so the list matches the Categories page. A filter leaves the empty ones out.
        var categoryNames = await _db.Categories
            .AsNoTracking()
            .Select(c => c.Name)
            .ToListAsync(cancellationToken);

        var byCategory = categoryNames
            .Select(name =>
            {
                var inCategory = products.Where(p => p.Category.Name == name).ToList();
                var value = inCategory.Sum(p => p.Quantity * p.Price);
                var share = totalValue == 0 ? 0 : Math.Round(value * 100 / totalValue, 1);
                return new CategoryStockValue(name, inCategory.Count, value, share);
            })
            .Where(c => !isFiltered || c.ProductCount > 0)
            .OrderByDescending(c => c.StockValue)
            .ThenBy(c => c.Category)
            .ToList();

        var reorder = products
            .Where(p => p.Status != StockStatus.InStock)
            // Out of stock first (most urgent), then the biggest shortfall.
            .OrderByDescending(p => p.Status)
            .ThenBy(p => p.MinStock == 0 ? 1 : (double)p.Quantity / p.MinStock)
            .ThenBy(p => p.Name)
            .Select(p => new ReorderItem(
                p.Id,
                p.Name,
                p.Sku,
                p.Category.Name,
                p.Quantity,
                p.MinStock,
                p.Status,
                Math.Max(p.MinStock * 2 - p.Quantity, 1),
                p.Supplier.Name,
                p.Supplier.ContactName,
                p.Supplier.Email,
                p.Supplier.Phone))
            .ToList();

        return new InventoryReport(totalValue, products.Count, supplierCount, byCategory, reorder);
    }
}
