
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using System.Security.Claims;

namespace Netflix_Projekt_2sem.Pages
{
    // Håndterer data og funktioner på forsiden
    public class IndexModel : PageModel
    {
        // Giver adgang til SQL-databasen
        private readonly ApplicationDbContext _context;

        // Indeholder de forskellige serielister
        public List<Netflix_Projekt_2sem.Series> AllSeries { get; set; } = new();
        public List<Netflix_Projekt_2sem.Series> NewSeries { get; set; } = new();
        public List<Netflix_Projekt_2sem.Series> RecentlyAdded { get; set; } = new();

        // Modtager databaseforbindelsen
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Henter serierne fra databasen
        public async Task OnGetAsync()
        {
            // Henter alle serier sammen med deres genrer
            AllSeries = await _context.Series
                .Include(s => s.Tags)
                .ToListAsync();

            // Henter nye serier med deres genrer
            NewSeries = await _context.Series
                .Include(s => s.Tags)
                .OrderByDescending(s => s.ReleaseYear)
                .ToListAsync();

            // Henter senest tilføjede serier med deres genrer
            RecentlyAdded = await _context.Series
                .Include(s => s.Tags)
                .OrderByDescending(s => s.SeriesId)
                .ToListAsync();
        }

        // Tilføjer en serie til watchlisten eller ændrer dens status
        public async Task<IActionResult> OnPostSetStatusAsync(int seriesId, string status)
        {
            // Henter brugerens ID fra login-cookiens Claims
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Kontrollerer, at brugeren er logget ind
            if (!int.TryParse(userIdValue, out int userId))
            {
                return RedirectToPage("/Login");
            }

            // Tillader kun de tre statusser, som databasen understøtter
            if (status != "WantToWatch" &&
                status != "Watching" &&
                status != "Watched")
            {
                return BadRequest();
            }

            // Kontrollerer, om serien allerede findes på brugerens watchliste
            var userSeries = await _context.UserSeries
                .FirstOrDefaultAsync(us =>
                    us.UserId == userId && us.SeriesId == seriesId);

            if (userSeries == null)
            {
                // Opretter en ny watchlist-post, hvis serien ikke findes
                userSeries = new UserSeries
                {
                    UserId = userId,
                    SeriesId = seriesId,
                    Status = status,
                    DateAdded = DateTime.Now
                };

                _context.UserSeries.Add(userSeries);
            }
            else
            {
                // Opdaterer status, hvis serien allerede findes
                userSeries.Status = status;
            }

            // Gemmer ændringen i databasen
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        // Fjerner en serie fra brugerens watchliste
        public async Task<IActionResult> OnPostRemoveFromWatchlistAsync(int seriesId)
        {
            // Henter brugerens ID fra login-cookiens Claims
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Kontrollerer, at brugeren er logget ind
            if (!int.TryParse(userIdValue, out int userId))
            {
                return RedirectToPage("/Login");
            }

            // Finder serien på den aktuelle brugers watchliste
            var userSeries = await _context.UserSeries
                .FirstOrDefaultAsync(us =>
                    us.UserId == userId && us.SeriesId == seriesId);

            // Fjerner posten, hvis den findes
            if (userSeries != null)
            {
                _context.UserSeries.Remove(userSeries);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
