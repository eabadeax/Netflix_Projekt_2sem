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
        public List<Netflix_Projekt_2sem.Series> PopularSeries { get; set; } = new();
        public List<Netflix_Projekt_2sem.Series> NewSeries { get; set; } = new();
        public List<Netflix_Projekt_2sem.Series> RecentlyAdded { get; set; } = new();
        public List<string> Genres { get; set; } = new();
        public Dictionary<int, string> WatchlistStatuses { get; set; } = new();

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

            // Sorterer serier efter udgivelsesdato
            NewSeries = AllSeries
                .OrderByDescending(s => s.ReleaseYear)
                .Take(4)
                .ToList();

            // Sorterer serier efter senest oprettede ID
            RecentlyAdded = AllSeries
                .OrderByDescending(s => s.SeriesId)
                .Take(4)
                .ToList();

            Genres = AllSeries
                .SelectMany(s => s.Tags)
                .Select(t => t.Name)
                .Distinct()
                .OrderBy(name => name)
                .ToList();

            // Sorterer serier efter antallet af brugere med serien på deres watchlist
            PopularSeries = await _context.Series
            .Include(s => s.Tags)
            .OrderByDescending(s => _context.UserSeries
            .Where(us => us.SeriesId == s.SeriesId)
            .Select(us => us.UserId)
            .Distinct()
            .Count())
            .ThenBy(s => s.SeriesId)
            .Take(4)
            .ToListAsync();

            // Henter den aktuelle brugers watchlist-statusser
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdValue, out int userId))
            {
                WatchlistStatuses = await _context.UserSeries
                    .Where(us => us.UserId == userId)
                    .ToDictionaryAsync(us => us.SeriesId, us => us.Status);
            }

            ViewData["WatchlistStatuses"] = WatchlistStatuses;
        }

        // Tilføjer en serie til watchlisten eller ændrer dens status
        public async Task<IActionResult> OnPostSetStatusAsync(int seriesId, string status, string? returnPage)
        {
            // Henter brugerens ID fra login-cookiens Claims
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Kontrollerer, at brugeren er logget ind
            if (!int.TryParse(userIdValue, out int userId))
            {
                return RedirectToPage("/Account/Login");
            }

            // Tillader kun de tre statusser, som databasen understøtter
            if (status != "WantToWatch" &&
                status != "Watching" &&
                status != "Watched")
            {
                return BadRequest();
            }

            // Kontrollerer, om serien findes i databasen
            bool seriesExists = await _context.Series
                .AnyAsync(s => s.SeriesId == seriesId);

            if (!seriesExists)
            {
                return NotFound();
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
            else if (userSeries.Status == status)
            {
                // Fjerner serien, hvis brugeren klikker på den aktive status
                _context.UserSeries.Remove(userSeries);
            }
            else
            {
                // Ændrer seriens status
                userSeries.Status = status;
            }

            // Gemmer ændringen i databasen
            await _context.SaveChangesAsync();

            // Sender brugeren tilbage til den relevante side
            return RedirectToPage(returnPage == "/Series" ? "/Series" : "/Index");
        }
    }
}
