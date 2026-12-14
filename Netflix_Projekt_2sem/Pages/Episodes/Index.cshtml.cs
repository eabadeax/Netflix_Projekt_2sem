
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;

namespace Netflix_Projekt_2sem.Pages.Episodes
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Giver adgang til databasen.
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indeholder alle serier, sæsoner og episoder.
        public List<Netflix_Projekt_2sem.Series> SeriesList { get; set; }
            = new List<Netflix_Projekt_2sem.Series>();

        // Henter serier med deres sæsoner og episoder fra databasen.
        public async Task OnGetAsync()
        {
            SeriesList = await _context.Series
                .Include(s => s.Seasons)
                .ThenInclude(s => s.Episodes)
                .ToListAsync();
        }
    }
}
