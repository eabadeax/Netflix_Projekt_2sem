using Netflix_Projekt_2sem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace Netflix_Projekt_2sem.Pages.Account
{
    public class LoginModel : PageModel
    {
        // Samme som register.cshtml.cs indtil OnPost

        private readonly ApplicationDbContext _context;

        public LoginModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Indtast e-mail eller brugernavn.")]
        public string LoginInput {get; set;} = "";

        [BindProperty]
        [Required(ErrorMessage = "Indtast adgangskode.")]
        public string Password {get; set;} = "";

        public void OnGet()
        {
        } 
        
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Finder brugeren i databasen via e-mailen eller brugernavnet, returnerer null hvis brugeren ikke findes
            User? user = await _context.Users.FirstOrDefaultAsync(u => u.Email == LoginInput || u.Username == LoginInput);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Forkert e-mail eller adgangskode.");

                return Page();
            }

            // Verficiferer den indtastede adgangskode mod den gemte hash
            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Forkert e-mail eller adgangskode.");

                return Page();
            }

            // Definerer brugerens oplysninger
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.isAdmin ? "Admin" : "User")
            };

            // Opretter brugeren til cookie authentication
            var claimsIdentity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            // Logger brugeren ind med en authentication cookie
            await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            claimsPrincipal);

            return RedirectToPage("/Index");
        }
    }
}