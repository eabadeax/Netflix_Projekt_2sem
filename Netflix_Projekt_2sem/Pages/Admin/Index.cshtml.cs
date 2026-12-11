using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Netflix_Projekt_2sem.Pages.Admin
{
    // Kun brugere med Admin-rollen må åbne siden.
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return Page();
        }
    }
}