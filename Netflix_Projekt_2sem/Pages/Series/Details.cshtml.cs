using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem.Data;
using System.Security.Claims;

namespace Netflix_Projekt_2sem.Pages.Series
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public Netflix_Projekt_2sem.Series Series { get; set; } = null!;
        public string CurrentStatus { get; set; } = "None";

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

            // Henter brugerens nuværende watchlist-status
            string? userIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdValue, out int userId))
            {
                var userSeries = await _context.UserSeries
                    .FirstOrDefaultAsync(us =>
                        us.UserId == userId &&
                        us.SeriesId == id);

                if (userSeries != null)
                {
                    CurrentStatus = userSeries.Status;
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(
    int id, string status)
        {
            // Kontrollerer brugerens login
            string? userIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return RedirectToPage("/Account/Login");
            }

            // Kontrollerer, om status er gyldig
            if (status != "WantToWatch" &&
                status != "Watching" &&
                status != "Watched" &&
                status != "None")
            {
                return BadRequest();
            }

            // Kontrollerer, om serien eksisterer
            bool seriesExists = await _context.Series
                .AnyAsync(s => s.SeriesId == id);

            if (!seriesExists)
            {
                return NotFound();
            }

            // Finder serien på brugerens watchlist
            var userSeries = await _context.UserSeries
                .FirstOrDefaultAsync(us =>
                    us.UserId == userId &&
                    us.SeriesId == id);

            // Fjerner serien fra brugerens watchlist
            if (status == "None")
            {
                if (userSeries != null)
                {
                    _context.UserSeries.Remove(userSeries);
                }
            }

            // Tilføjer serien til brugerens watchlist
            else if (userSeries == null)
            {
                userSeries = new UserSeries
                {
                    UserId = userId,
                    SeriesId = id,
                    Status = status,
                    DateAdded = DateTime.Now
                };

                _context.UserSeries.Add(userSeries);
            }

            // Opdaterer seriens eksisterende status
            else
            {
                userSeries.Status = status;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = status == "None"
                ? "Serien er fjernet fra din liste."
                : "Din watchlist er opdateret.";

            return RedirectToPage(new { id });
        }
    }
}