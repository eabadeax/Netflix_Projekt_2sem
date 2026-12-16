
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;

namespace Netflix_Projekt_2sem.Pages.Series
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Giver adgang til databasen.
        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indeholder serien, som skal redigeres.
        [BindProperty]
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


        // Gemmer de ændrede oplysninger om serien.
        public async Task<IActionResult> OnPostAsync()
        {
            // Kontrollerer om formularens oplysninger er gyldige.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Finder den eksisterende serie i databasen.
            var existingSeries = await _context.Series.FindAsync(Series.SeriesId);

            // Hvis serien ikke findes, vises en fejl.
            if (existingSeries == null)
            {
                return NotFound();
            }

            // Opdaterer seriens oplysninger med de nye værdier.
            existingSeries.Title = Series.Title;
            existingSeries.Description = Series.Description;
            existingSeries.ReleaseYear = Series.ReleaseYear;
            existingSeries.Image = Series.Image;

            // Gemmer ændringerne i databasen.
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Serien er opdateret.";

            // Sender brugeren tilbage til serieoversigten.
            return RedirectToPage("Index");
        }

    }
}
