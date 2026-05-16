using CargoManagementSystem.API.Modules.Authentication.Models;
using CargoManagementSystem.API.Modules.Bookings.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManagementSystem.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            // User configuration
            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(x => x.UserRole)
                .HasConversion<string>();

            // Booking relationship
            modelBuilder.Entity<Booking>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId);

            base.OnModelCreating(modelBuilder);
        }
    }
}