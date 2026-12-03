using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<ResidentialClient> ResidentialClients { get; set; }
        public DbSet<BusinessClient> BusinessClients { get; set; }
        public DbSet<SecuritySettings> SecuritySettings { get; set; }
        public DbSet<PasswordHistory> PasswordHistory { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<SecuritySettings>().HasKey(settings => settings.Id);
            builder.Entity<LoginAttempt>()
                .Property(attempt => attempt.AuthenticationMethod)
                .HasMaxLength(32);
            builder.Entity<LoginAttempt>()
                .HasOne(attempt => attempt.User)
                .WithMany()
                .HasForeignKey(attempt => attempt.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            builder.Entity<LoginAttempt>()
                .HasIndex(attempt => new { attempt.UserId, attempt.AttemptedAtUtc });
            builder.Entity<LoginAttempt>()
                .HasIndex(attempt => attempt.AttemptedAtUtc);
            builder.Entity<PasswordHistory>()
                .HasOne(history => history.User)
                .WithMany()
                .HasForeignKey(history => history.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ResidentialClient>().HasData(
                new ResidentialClient { Id = 1, FirstName = "Marie", LastName = "Tremblay" },
                new ResidentialClient { Id = 2, FirstName = "Jean", LastName = "Gagnon" },
                new ResidentialClient { Id = 3, FirstName = "Sophie", LastName = "Roy" });

            builder.Entity<BusinessClient>().HasData(
                new BusinessClient { Id = 1, FirstName = "Luc", LastName = "Bouchard", CompanyName = "Bouchard Inc." },
                new BusinessClient { Id = 2, FirstName = "Anne", LastName = "Lavoie", CompanyName = "Lavoie Consulting" },
                new BusinessClient { Id = 3, FirstName = "Marc", LastName = "Côté", CompanyName = "Côté & Fils" });
        }
    }
}
