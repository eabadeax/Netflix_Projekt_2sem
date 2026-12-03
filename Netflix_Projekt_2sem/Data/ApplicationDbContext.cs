
using Microsoft.EntityFrameworkCore;
using Netflix_Projekt_2sem;

namespace Netflix_Projekt_2sem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Series> Series { get; set; }
        public DbSet<Season> Seasons { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<Tag> Tags { get; set; }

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

            modelBuilder.Entity<Tag>()
                .HasIndex(t => t.Name)
                .IsUnique();

            modelBuilder.Entity<Series>()
                .HasIndex(s => s.Description)
                .IsUnique();
        }
    }
}
