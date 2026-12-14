
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Netflix_Projekt_2sem;
using Netflix_Projekt_2sem.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrerer Razor Pages til hjemmesidens sider
builder.Services.AddRazorPages();

// Opretter forbindelse til SQL Server gennem Entity Framework Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrerer repository, som bruges til at hente og ændre brugerens serier
builder.Services.AddScoped<UserSeriesRepository>();

// Aktiverer Cookie Authentication til det eksisterende login-system
builder.Services.AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Sender brugere uden login til login-siden
        options.LoginPath = "/Login";

        // Sender brugere uden administratorrettigheder til adgang nægtet-siden
        options.AccessDeniedPath = "/AccessDenied";
    });

// Aktiverer kontrol af brugerens adgangsrettigheder
builder.Services.AddAuthorization();

// Bygger applikationen efter registrering af alle services
var app = builder.Build();

// Konfigurerer fejlbehandling, hvis hjemmesiden ikke kører i udviklingstilstand
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Omdirigerer HTTP til HTTPS
app.UseHttpsRedirection();

// Aktiverer routing til hjemmesidens sider
app.UseRouting();

// Kontrollerer brugerens login-cookie
app.UseAuthentication();

// Kontrollerer brugerens adgangsrettigheder
app.UseAuthorization();

// Gør statiske filer tilgængelige
app.MapStaticAssets();

// Gør Razor Pages tilgængelige
app.MapRazorPages()
    .WithStaticAssets();

// Starter hjemmesiden
app.Run();
