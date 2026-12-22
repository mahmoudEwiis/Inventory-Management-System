using System.Globalization;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Web.Exports;
using InventoryManagement.Web.Extensions;
using InventoryManagement.Web.Localization;
using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Controllers;

[Route("api/stock")]
[ApiController]
public class StockController : ControllerBase
{
    private readonly IStockService _stockService;
    private readonly AppTimeZone _timeZone;
    private readonly IStringLocalizer<SharedResource> L;

    public StockController(IStockService stockService, AppTimeZone timeZone, IStringLocalizer<SharedResource> localizer)
    {
        _stockService = stockService;
        _timeZone = timeZone;
        L = localizer;
    }

    /// <summary>
    /// GET api/stock/export → a CSV file of the stock history, with the same filter
    /// as the Stock History page. No parameters: every movement.
    /// </summary>
    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] StockHistoryQuery query, CancellationToken cancellationToken)
    {
        var rows = await _stockService.GetAllHistoryAsync(query.ToFilter(_timeZone), cancellationToken);

        string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        var csv = CsvFile.Build(
            [
                "#", L["Date"], L["Product name"], L["SKU"], L["Reason"], L["Change"],
                L["Balance"], L["Done by"], L["Reference"], L["Note"], L["Reverses"]
            ],
            rows.Select(m => new[]
            {
                CsvFile.Value(Number(m.Id)),
                CsvFile.Value(_timeZone.FromUtc(m.CreatedAtUtc).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)),
                CsvFile.Text(m.ProductName),
                CsvFile.Text(m.ProductSku),
                CsvFile.Value(m.Reason.ReasonLabel(L)),
                CsvFile.Value(Number(m.Change)),
                CsvFile.Value(Number(m.BalanceAfter)),
                CsvFile.Text(m.CreatedBy),
                CsvFile.Text(m.Reference),
                CsvFile.Text(m.Note),
                CsvFile.Value(m.ReversesId is { } id ? Number(id) : "")
            }));

        var today = _timeZone.FromUtc(DateTime.UtcNow);
        return File(csv, "text/csv; charset=utf-8", $"stock-history-{today:yyyy-MM-dd}.csv");
    }
}
