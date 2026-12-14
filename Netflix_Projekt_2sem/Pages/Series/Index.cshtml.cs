
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;

namespace Netflix_Projekt_2sem.Pages.Series
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Giver siden adgang til databasen
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indeholder alle serier, som skal vises på siden
        public List<Netflix_Projekt_2sem.Series> SeriesList { get; set; }
            = new List<Netflix_Projekt_2sem.Series>();

        // Henter alle serier fra databasen, når siden åbnes
        public async Task OnGetAsync()
        {
            SeriesList = await _context.Series.ToListAsync();
        }
    }
}
