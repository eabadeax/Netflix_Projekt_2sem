
using Microsoft.EntityFrameworkCore;

namespace Netflix_Projekt_2sem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // Sikrer, at en bruger kun kan tilføje den samme serie én gang
   

        public DbSet<User> Users { get; set; }
        public DbSet<Series> Series { get; set; }
        public DbSet<Season> Seasons { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<UserSeries> UserSeries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Series og Season
            modelBuilder.Entity<Series>()
                .HasMany(s => s.Seasons)
                .WithOne(s => s.Series)
                .HasForeignKey(s => s.SeriesId);

            // Season og Episode
            modelBuilder.Entity<Season>()
                .HasMany(s => s.Episodes)
                .WithOne(e => e.Season)
                .HasForeignKey(e => e.SeasonId);

            // Series og Tag
            modelBuilder.Entity<Series>()
                .HasMany(s => s.Tags)
                .WithOne(t => t.Series)
                .HasForeignKey(t => t.SeriesId);

            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Series>().ToTable("Series");
            modelBuilder.Entity<Season>().ToTable("Season");
            modelBuilder.Entity<Episode>().ToTable("Episode");
            modelBuilder.Entity<Tag>().ToTable("Tag");

            modelBuilder.Entity<User>()
                .Property(u => u.Email).HasColumnName("Mail");

            modelBuilder.Entity<User>()
                .Property(u => u.Username).HasColumnName("UserName");

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash).HasColumnName("Password");

            modelBuilder.Entity<Series>()
                .Property(s => s.Description).HasColumnName("Description");

            modelBuilder.Entity<Series>()
                .Property(s => s.ReleaseYear)
                .HasColumnType("date");

            modelBuilder.Entity<Episode>()
                .Property(e => e.Title).HasColumnName("EpisodeName");

            modelBuilder.Entity<Episode>()
                .Property(e => e.Description).HasColumnName("EpisodeDescription");

            

            // Tilføj her:
            modelBuilder.Entity<Episode>()
                .HasIndex(e => e.Title)
                .IsUnique();

            modelBuilder.Entity<Episode>()
                .HasIndex(e => e.Description)
                .IsUnique();
            
            // Angiver hvilken SQL-tabel UserSeries-modellen skal bruge
            modelBuilder.Entity<UserSeries>().ToTable("UserSeries");

// Angiver primærnøglen for brugerens serieliste
            modelBuilder.Entity<UserSeries>()
                .HasKey(us => us.UserSeriesId);

// Sikrer, at en bruger kun kan tilføje den samme serie én gang
            modelBuilder.Entity<UserSeries>()
                .HasIndex(us => new { us.UserId, us.SeriesId })
                .IsUnique();

            // Tekstfelter i databasen
            modelBuilder.Entity<Series>()
                .Property(s => s.Title).HasColumnType("varchar(255)");

            modelBuilder.Entity<Series>()
                .Property(s => s.Description).HasColumnType("varchar(255)");

            modelBuilder.Entity<User>()
                .Property(u => u.Email).HasColumnType("varchar(255)");

            modelBuilder.Entity<User>()
                .Property(u => u.Username).HasColumnType("varchar(255)");

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash).HasColumnType("varchar(255)");

            // User skal have unikt brugernavn og mail
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // IsAdmin har standardværdien false
            modelBuilder.Entity<User>()
                .Property(u => u.isAdmin)
                .HasColumnName("IsAdmin")
                .HasDefaultValue(false);

            modelBuilder.Entity<Episode>()
                .Property(e => e.Title).HasColumnType("varchar(255)");

            modelBuilder.Entity<Episode>()
                .Property(e => e.Description).HasColumnType("varchar(255)");

            modelBuilder.Entity<Tag>()
                .Property(t => t.Name).HasColumnType("varchar(255)");

            // Tillader, at flere serier kan have samme genre
            modelBuilder.Entity<Tag>()
                .HasIndex(t => t.Name);

            modelBuilder.Entity<Series>()
                .HasIndex(s => s.Description)
                .IsUnique();
            
            // Sikrer, at en bruger kun kan tilføje den samme serie én gang
            modelBuilder.Entity<UserSeries>()
                .HasIndex(us => new { us.UserId, us.SeriesId })
                .IsUnique();
            
            // Forbinder UserSeries med den bruger, der har tilføjet serien
            modelBuilder.Entity<UserSeries>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(us => us.UserId);

// Forbinder UserSeries med den serie, brugeren har tilføjet
            modelBuilder.Entity<UserSeries>()
                .HasOne<Series>()
                .WithMany()
                .HasForeignKey(us => us.SeriesId);
        }
    }
}
