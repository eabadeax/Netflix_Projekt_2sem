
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

    // Giver adgang til funktionerne i UserSeriesRepository
    private readonly UserSeriesRepository _repository;

    // Indeholder alle serier, som skal vises på siden
    public List<Netflix_Projekt_2sem.Series> AllSeries { get; set; } = new();

    // Modtager databaseforbindelsen og repository gennem Dependency Injection
    public SeriesModel(
        ApplicationDbContext context,
        UserSeriesRepository repository)
    {
        _context = context;
        _repository = repository;
    }

    // Henter alle serier fra databasen, når siden åbnes
    public async Task OnGetAsync()
    {
        // Henter serierne sammen med deres tilknyttede genrer
        AllSeries = await _context.Series
            .Include(s => s.Tags)
            .ToListAsync();
    }

    // Modtager klikket på knappen "Tilføj til min watchlist"
    public async Task<IActionResult> OnPostAddToWatchlist(int seriesId)
    {
        // Henter brugerens ID fra login-cookiens Claims
        string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        // Kontrollerer, om brugeren er logget ind
        if (!int.TryParse(userIdValue, out int userId))
        {
            return RedirectToPage("/Account/Login");
        }

        bool seriesExists = await _context.Series
            .AnyAsync(s => s.SeriesId == seriesId);

        if (!seriesExists)
        {
            return NotFound();
        }

        try
        {
            // Tilføjer serien til den indloggede brugers watchlist
            _repository.AddSeries(userId, seriesId);

            // Viser en besked efter tilføjelsen
            TempData["Message"] = "Serien er tilføjet til din watchlist.";
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            // Viser en besked, hvis serien allerede findes på brugerens watchlist
            TempData["Message"] = "Serien er allerede tilføjet til din watchlist.";
        }

        // Sender brugeren tilbage til siden med alle serier
        return RedirectToPage();
    }
}
