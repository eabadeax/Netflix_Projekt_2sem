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
    }
}
