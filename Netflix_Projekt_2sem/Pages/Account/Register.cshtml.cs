using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Netflix_Projekt_2sem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Netflix_Projekt_2sem.Pages.Account
{
    public class RegisterModel : PageModel
    {
        // Modtager databasekonteksten via dependency injection
        private readonly ApplicationDbContext _context;

        public RegisterModel(ApplicationDbContext context)
        {
            _context = context;
        }

        //Binder formularens input til properties + validerer oplysningerne
        [BindProperty]
        [Required(ErrorMessage = "Feltet skal udfyldes.")]
        [RegularExpression(@"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        ErrorMessage = "Indtast en gyldig e-mailadresse.")]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Feltet skal udfyldes.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ0-9_]{3,20}$",
        ErrorMessage = "Brugernavnet skal være 3-20 tegn og må kun indeholde bogstaver, tal og underscore.")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Feltet skal udfyldes.")]
        [StringLength(128, MinimumLength = 15, ErrorMessage = "Adgangskoden skal være mellem 15 og 128 tegn.")]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Feltet skal udfyldes.")]
        [Compare(nameof(Password), ErrorMessage = "Adgangskoderne er ikke ens.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Stopper brugerregistreringen, hvis brugerens input er ugyldigt
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Undersøger om e-mailen allerede findes i databasen
            bool emailExists = await _context.Users.AnyAsync(u => u.Email == Email);

            if (emailExists)
            {
                ModelState.AddModelError(nameof(Email),
                    "E-mailadressen er allerede i brug.");

                return Page();
            }

            // Undersøger om brugernavnet allerede findes i databasen
            bool usernameExists = await _context.Users
                .AnyAsync(u => u.Username == Username);

            if (usernameExists)
            {
                ModelState.AddModelError(nameof(Username),
                    "Brugernavnet er allerede i brug.");

                return Page();
            }

            // Opretter en ny bruger (uden admin)
            User user = new User
            {
                Email = Email,
                Username = Username,
                isAdmin = false
            };

            // Hasher adgangskoden, så den ikke gemmes som alm. tekst
            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, Password);

            // Tilføjer brugeren til EF Cores Change Tracker
            _context.Users.Add(user);

            // Gemmer brugeren i databasen
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Din konto er nu oprettet. Du kan logge ind.";

            return RedirectToPage("/Account/Login");
        }
    }
}