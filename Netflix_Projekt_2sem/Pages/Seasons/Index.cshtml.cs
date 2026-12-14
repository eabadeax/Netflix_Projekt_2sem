
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;

namespace Netflix_Projekt_2sem.Pages.Seasons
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

        // Indeholder alle serier og deres sæsoner.
        public List<Netflix_Projekt_2sem.Series> SeriesList { get; set; }
            = new List<Netflix_Projekt_2sem.Series>();

        // Henter serier og deres tilhørende sæsoner fra databasen.
        public async Task OnGetAsync()
        {
            SeriesList = await _context.Series
                .Include(s => s.Seasons)
                .ToListAsync();
        }

        // hvad gør denne kode?= henter alle serier fra database,og
        // henter de sæsoner der hører til hver serie, og gør oplysningerne
        // tilgængelig på razor siden.
    }
}
