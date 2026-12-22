using InventoryManagement.Application.Models;

namespace InventoryManagement.Application.Interfaces;

public interface IReportService
{
    /// <summary>
    /// The report over all products, or only those of one category and/or one supplier.
    /// </summary>
    Task<InventoryReport> GetInventoryReportAsync(
        int? categoryId = null,
        int? supplierId = null,
        CancellationToken cancellationToken = default);
}
