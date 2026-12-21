using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages;

public class IndexModel : PageModel
{
    // "/" opens the dashboard.
    public IActionResult OnGet() => RedirectToPage("/Dashboard/Index");
}
