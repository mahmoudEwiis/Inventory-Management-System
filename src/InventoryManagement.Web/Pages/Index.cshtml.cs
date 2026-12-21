using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryManagement.Web.Pages;

public class IndexModel : PageModel
{
    // The app has no home page of its own yet: "/" opens the product list.
    public IActionResult OnGet() => RedirectToPage("/Products/Index");
}
