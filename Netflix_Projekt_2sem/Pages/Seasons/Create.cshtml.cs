
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;

namespace Netflix_Projekt_2sem.Pages.Seasons
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Giver adgang til databasen.
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indeholder oplysningerne om den nye sæson.
        [BindProperty]
        public Netflix_Projekt_2sem.Season Season { get; set; }
            = new Netflix_Projekt_2sem.Season();

        // Indeholder serierne, som admin kan vælge imellem.
        public List<SelectListItem> SeriesOptions { get; set; }
            = new List<SelectListItem>();

        // Henter serierne fra databasen, når siden åbnes.
        public async Task OnGetAsync(int? seriesId)
        {
            await LoadSeriesOptionsAsync();

            // Hvis admin kom fra en bestemt serie, vælges den automatisk.
            if (seriesId.HasValue)
            {
                Season.SeriesId = seriesId.Value;
            }
        }

        // Gemmer den nye sæson i databasen.
        public async Task<IActionResult> OnPostAsync()
        {
            // Kontrollerer om formularens oplysninger er gyldige.
            if (!ModelState.IsValid)
            {
                await LoadSeriesOptionsAsync();
                return Page();
            }

            // Kontrollerer om den valgte serie findes.
            var existingSeries = await _context.Series
                .FindAsync(Season.SeriesId);

            if (existingSeries == null)
            {
                ModelState.AddModelError(
                    "Season.SeriesId", "Vælg en gyldig serie.");

                await LoadSeriesOptionsAsync();
                return Page();
            }

            // Kontrollerer om sæsonnummeret allerede findes på serien
            bool seasonExists = await _context.Seasons
                .AnyAsync(s =>
                    s.SeriesId == Season.SeriesId &&
                    s.SeasonNumber == Season.SeasonNumber);

            if (seasonExists)
            {
                ModelState.AddModelError("Season.SeasonNumber",
                    "Denne sæson findes allerede på serien.");

                await LoadSeriesOptionsAsync();

                return Page();
            }

            // Tilføjer den nye sæson til databasen.
            _context.Seasons.Add(Season);

            // Gemmer sæsonen i SQL-databasen.
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sæsonen er oprettet.";

            // Sender admin tilbage til oversigten over sæsoner.
            return RedirectToPage("Index");
        }

        // Henter alle serier til dropdown-listen.
        private async Task LoadSeriesOptionsAsync()
        {
            SeriesOptions = await _context.Series
                .OrderBy(s => s.Title)
                .Select(s => new SelectListItem
                {
                    Value = s.SeriesId.ToString(),
                    Text = s.Title
                })
                .ToListAsync();
        }
    }
}
