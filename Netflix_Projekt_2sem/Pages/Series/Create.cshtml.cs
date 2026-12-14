
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Netflix_Projekt_2sem.Data;
using Microsoft.AspNetCore.Authorization;


namespace Netflix_Projekt_2sem.Pages.Series
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Gør det muligt at bruge databasen på denne side.
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Indeholder oplysningerne om serien fra formularen.
        [BindProperty]
        public Netflix_Projekt_2sem.Series Series { get; set; }
            = new Netflix_Projekt_2sem.Series
            {
                ReleaseYear = DateTime.Today
            };

        // Kaldes når admin trykker på Opret serie.
        public async Task<IActionResult> OnPostAsync()
        {
            // Kontrollerer om formularens oplysninger er gyldige.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Tilføjer den nye serie til databasen.
            _context.Series.Add(Series);

            // Gemmer ændringerne i SQL-databasen.
            await _context.SaveChangesAsync();

            // Sender brugeren tilbage til oversigten over serier.
            return RedirectToPage("Index");

            //hvad gør koden?= Opretter forbindelse til din ApplicationDbContext
            //-Modtager oplysningerne fra formularen.- Tilføjer serien til Series-tabellen.
            //- Gemmer serien i databasen. - Sender brugeren tilbage til serieoversigten.
        }
    }
}
