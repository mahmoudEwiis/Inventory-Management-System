using System.Globalization;
using InventoryManagement.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace InventoryManagement.Web.Extensions;

/// <summary>How a stock movement looks on screen.</summary>
public static class StockDisplayExtensions
{
    public static string ReasonLabel(this StockReason reason, IStringLocalizer L) => reason switch
    {
        StockReason.Received => L["Received from supplier"],
        StockReason.CustomerReturn => L["Customer return"],
        StockReason.Sold => L["Sale"],
        StockReason.Damaged => L["Damaged"],
        StockReason.Lost => L["Lost or stolen"],
        StockReason.Expired => L["Expired"],
        StockReason.Count => L["Stock count"],
        StockReason.Opening => L["Opening stock"],
        StockReason.Reversal => L["Reversal"],
        _ => reason.ToString()
    };

    /// <summary>"+50", "-20" or "0". Show it inside dir="ltr", or Arabic moves the sign.</summary>
    public static string SignedChange(this int change) =>
        change.ToString("+0;-0;0", CultureInfo.InvariantCulture);

    /// <summary>The reasons a person can pick, grouped by what they do to the stock.</summary>
    public static IReadOnlyList<SelectListItem> StockReasonOptions(IStringLocalizer L)
    {
        IEnumerable<SelectListItem> Group(string name, IEnumerable<StockReason> reasons)
        {
            var group = new SelectListGroup { Name = name };
            return reasons.Select(r => new SelectListItem(r.ReasonLabel(L), r.ToString()) { Group = group });
        }

        return
        [
            .. Group(L["Add stock"], StockReasons.Adding),
            .. Group(L["Remove stock"], StockReasons.Removing),
            .. Group(L["Correct the quantity"], [StockReason.Count])
        ];
    }
}
