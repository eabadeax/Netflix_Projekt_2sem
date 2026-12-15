using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using System.Security.Claims;

namespace Netflix_Projekt_2sem.Pages
{
    // Denne klasse håndterer logikken på brugerens profilside
    [Authorize]
    public class Profile : PageModel
    {
        // Repository bruges til at hente brugerens serier fra SQL-databasen
        private readonly ApplicationDbContext _context;

        // Liste over serier, som brugeren gerne vil se
        public List<Netflix_Projekt_2sem.Series> WantToWatch { get; set; } = new();

        // Liste over serier, som brugeren er i gang med at se
        public List<Netflix_Projekt_2sem.Series> Watching { get; set; } = new();

        // Liste over serier, som brugeren allerede har set
        public List<Netflix_Projekt_2sem.Series> Watched { get; set; } = new();

        // Besked, der vises, hvis brugeren ikke er logget ind
        public string? ErrorMessage { get; set; }

        // Constructor modtager repository gennem Dependency Injection
        public Profile(ApplicationDbContext context)
        {
            _context = context;
        }

        // OnGet køres, når brugeren åbner profilsiden
        public async Task OnGetAsync()
        {
            // Henter brugerens ID fra login-cookiens Claims
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Kontrollerer, om brugeren er logget ind, og om ID'et er gyldigt
            if (!int.TryParse(userIdValue, out int userId))
            {
                ErrorMessage = "Du skal være logget ind for at se din profil.";
                return;
            }

            // Henter brugerens serier, som vedkommende gerne vil se
            WantToWatch =  await GetSeriesByStatusAsync(userId, "WantToWatch");

            // Henter brugerens serier, som vedkommende er i gang med
            Watching = await GetSeriesByStatusAsync(userId, "Watching");

            // Henter brugerens serier, som vedkommende har afsluttet
            Watched = await GetSeriesByStatusAsync(userId, "Watched");
        }

        private async Task<List<Netflix_Projekt_2sem.Series>> GetSeriesByStatusAsync(
            int userId, string status)
        {
            return await _context.Series
                .Include(s => s.Tags)
                .Where(s => _context.UserSeries.Any(us =>
                    us.UserId == userId &&
                    us.SeriesId == s.SeriesId &&
                    us.Status == status))
                .ToListAsync();
        }
    }
}
