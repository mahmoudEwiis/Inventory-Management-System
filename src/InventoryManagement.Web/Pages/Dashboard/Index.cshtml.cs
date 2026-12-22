using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Enums;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Dashboard;

/// <summary>
/// The home page: a short overview built from the same report as the Reports page.
/// </summary>
public class IndexModel : PageModel
{
    /// <summary>How many urgent products the "Needs attention" list shows.</summary>
    public const int AttentionListSize = 5;

    private readonly IReportService _reportService;

    public IndexModel(IReportService reportService)
    {
        _reportService = reportService;
    }

    public InventoryReport Report { get; private set; } = null!;

    public int InStockCount { get; private set; }
    public int LowStockCount { get; private set; }
    public int OutOfStockCount { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Report = await _reportService.GetInventoryReportAsync(cancellationToken: cancellationToken);

        // The reorder list holds every product that isn't In Stock.
        LowStockCount = Report.Reorder.Count(r => r.Status == StockStatus.LowStock);
        OutOfStockCount = Report.Reorder.Count(r => r.Status == StockStatus.OutOfStock);
        InStockCount = Report.ProductCount - LowStockCount - OutOfStockCount;
    }

    /// <summary>Share of all products, rounded to a whole percent.</summary>
    public int PercentOfProducts(int count) =>
        Report.ProductCount == 0 ? 0 : (int)Math.Round(count * 100.0 / Report.ProductCount);
}
