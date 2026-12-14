using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;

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

            // Henter alle serier sammen med deres tilknyttede genrer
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
    }
}