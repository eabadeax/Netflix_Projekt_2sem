using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;

namespace Netflix_Projekt_2sem.Pages.Series
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public Netflix_Projekt_2sem.Series Series { get; set; } = null!;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var series = await _context.Series
                .Include(s => s.Tags)
                .Include(s => s.Seasons)
                    .ThenInclude(s => s.Episodes)
                .FirstOrDefaultAsync(s => s.SeriesId == id);

            if (series == null)
            {
                return NotFound();
            }

            Series = series;

            return Page();
        }
    }
}