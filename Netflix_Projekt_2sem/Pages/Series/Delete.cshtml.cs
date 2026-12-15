
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;

namespace Netflix_Projekt_2sem.Pages.Series
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Giver adgang til databasen.
        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indeholder serien, der skal slettes.
        public Netflix_Projekt_2sem.Series Series { get; set; }

        // Henter den valgte serie fra databasen.
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var series = await _context.Series.FindAsync(id);

            if (series == null)
            {
                return NotFound();
            }

            Series = series;

            return Page();
        }

        // Sletter serien, når admin bekræfter sletningen.
        public async Task<IActionResult> OnPostAsync(int id)
        {
            // Finder serien i databasen.
            var series = await _context.Series.FindAsync(id);

            // Hvis serien ikke findes, vises en fejl.
            if (series == null)
            {
                return NotFound();
            }

            // Fjerner serien fra databasen.
            _context.Series.Remove(series);

            // Gemmer sletningen i databasen.
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Serien er slettet.";

            // Sender admin tilbage til serieoversigten.
            return RedirectToPage("Index");
        }
    }
}
