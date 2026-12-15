
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Netflix_Projekt_2sem.Data;
using System.Security.Claims;

namespace Netflix_Projekt_2sem.Pages;

// Håndterer visning af serier og tilføjelse til brugerens watchlist
public class SeriesModel : PageModel
{
    // Giver adgang til serierne i SQL-databasen
    private readonly ApplicationDbContext _context;

    // Indeholder alle serier, som skal vises på siden
    public List<Netflix_Projekt_2sem.Series> AllSeries { get; set; } = new();

    public Dictionary<int, string> WatchlistStatuses { get; set; }
        = new();

    // Modtager databaseforbindelsen og repository gennem Dependency Injection
    public SeriesModel(ApplicationDbContext context)
    {
        _context = context;
    }

    // Henter alle serier fra databasen, når siden åbnes
    public async Task OnGetAsync()
    {
        // Henter serierne sammen med deres tilknyttede genrer
        AllSeries = await _context.Series
            .Include(s => s.Tags)
            .ToListAsync();
        
        // Henter brugerens ID fra login-cookien
        string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // Kontrollerer, om brugeren er logget ind
        if (int.TryParse(userIdValue, out int userId))
        {
            WatchlistStatuses = await _context.UserSeries
                .Where(us => us.UserId == userId)
                .ToDictionaryAsync(us => us.SeriesId, us => us.Status);
        }

        ViewData["WatchlistStatuses"] = WatchlistStatuses;
    }
}
