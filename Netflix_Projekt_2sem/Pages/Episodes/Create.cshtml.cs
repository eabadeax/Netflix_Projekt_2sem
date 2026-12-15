
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;

namespace Netflix_Projekt_2sem.Pages.Episodes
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

        // Indeholder oplysningerne om den nye episode.
        [BindProperty]
        public Netflix_Projekt_2sem.Episode Episode { get; set; }
            = new Netflix_Projekt_2sem.Episode();

        // Indeholder sæsonerne, som admin kan vælge imellem.
        public List<SelectListItem> SeasonOptions { get; set; }
            = new List<SelectListItem>();

        // Henter sæsonerne fra databasen, når siden åbnes.
        public async Task OnGetAsync(int? seasonId)
        {
            await LoadSeasonOptionsAsync();

            // Hvis admin kom fra en bestemt sæson, vælges den automatisk.
            if (seasonId.HasValue)
            {
                Episode.SeasonId = seasonId.Value;
            }
        }

        // Gemmer den nye episode i databasen.
        public async Task<IActionResult> OnPostAsync()
        {
            // Kontrollerer om formularens oplysninger er gyldige.
            if (!ModelState.IsValid)
            {
                await LoadSeasonOptionsAsync();
                return Page();
            }

            // Kontrollerer om den valgte sæson findes.
            var existingSeason = await _context.Seasons
                .FindAsync(Episode.SeasonId);

            if (existingSeason == null)
            {
                ModelState.AddModelError(
                    "Episode.SeasonId", "Vælg en gyldig sæson.");

                await LoadSeasonOptionsAsync();
                return Page();
            }

            // Kontrollerer om episodenummeret allerede findes i sæsonen
            bool episodeExists = await _context.Episodes
                .AnyAsync(e =>
                    e.SeasonId == Episode.SeasonId &&
                    e.EpisodeNumber == Episode.EpisodeNumber);

            if (episodeExists)
            {
                ModelState.AddModelError("Episode.EpisodeNumber",
                    "Denne episode findes allerede i sæsonen.");

                await LoadSeasonOptionsAsync();

                return Page();
            }

            // Tilføjer den nye episode til databasen.
            _context.Episodes.Add(Episode);

            // Gemmer episoden i SQL-databasen.
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Episoden er oprettet.";

            // Sender admin tilbage til episodeoversigten.
            return RedirectToPage("Index");
        }

        // Henter alle sæsoner til dropdown-listen.
        private async Task LoadSeasonOptionsAsync()
        {
            SeasonOptions = await _context.Seasons
                .Include(s => s.Series)
                .Where(s => s.Series != null)
                .OrderBy(s => s.Series!.Title)
                .ThenBy(s => s.SeasonNumber)
                .Select(s => new SelectListItem
                {
                    Value = s.SeasonId.ToString(),
                    Text = s.Series!.Title + " - Sæson " + s.SeasonNumber
                })
                .ToListAsync();
        }
    }
}
