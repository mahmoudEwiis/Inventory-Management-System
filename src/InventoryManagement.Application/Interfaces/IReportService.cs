using InventoryManagement.Application.Models;

namespace InventoryManagement.Application.Interfaces;

public interface IReportService
{
    Task<InventoryReport> GetInventoryReportAsync(CancellationToken cancellationToken = default);
}
