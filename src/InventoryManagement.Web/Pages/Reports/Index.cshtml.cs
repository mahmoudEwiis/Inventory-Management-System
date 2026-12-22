using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Models;
using InventoryManagement.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly IReportService _reportService;
    private readonly ICategoryService _categoryService;
    private readonly ISupplierService _supplierService;

    public IndexModel(IReportService reportService, ICategoryService categoryService, ISupplierService supplierService)
    {
        _reportService = reportService;
        _categoryService = categoryService;
        _supplierService = supplierService;
    }

    /// <summary>Category id; filters the whole report.</summary>
    [BindProperty(SupportsGet = true)]
    public int? Category { get; set; }

    /// <summary>Supplier id; filters the whole report.</summary>
    [BindProperty(SupportsGet = true)]
    public int? Supplier { get; set; }

    /// <summary>LowStock or OutOfStock; filters the reorder list only.</summary>
    [BindProperty(SupportsGet = true)]
    public StockStatus? Status { get; set; }

    public InventoryReport Report { get; private set; } = null!;

    /// <summary>The reorder list after the status filter.</summary>
    public IReadOnlyList<ReorderItem> Reorder { get; private set; } = [];

    public IReadOnlyList<CategorySummary> Categories { get; private set; } = [];
    public IReadOnlyList<SupplierSummary> Suppliers { get; private set; } = [];

    public bool IsFiltered => Category is not null || Supplier is not null;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Categories = await _categoryService.GetAllAsync(cancellationToken);
        Suppliers = await _supplierService.GetAllAsync(cancellationToken);

        // A value that doesn't exist (an old link, a typo) shows everything.
        Category = Categories.Any(c => c.Id == Category) ? Category : null;
        Supplier = Suppliers.Any(s => s.Id == Supplier) ? Supplier : null;
        Status = Status is StockStatus.LowStock or StockStatus.OutOfStock ? Status : null;

        Report = await _reportService.GetInventoryReportAsync(Category, Supplier, cancellationToken);
        Reorder = Status is null
            ? Report.Reorder
            : Report.Reorder.Where(r => r.Status == Status).ToList();
    }
}
