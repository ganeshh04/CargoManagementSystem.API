using CargoManagementSystem.API.Modules.Authentication.Models;
using CargoManagementSystem.API.Modules.AWBManagement.Models;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoTracking.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using CargoManagementSystem.API.Modules.Warehouse.Models;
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
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<ULD> ULDs { get; set; }
        public DbSet<CargoTrackings>CargoTrackings{ get; set; }
        public DbSet<WarehouseCargo>WarehouseCargos{ get; set; }
        public DbSet<AWB> AWBs { get; set; }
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

            

            modelBuilder.Entity<Booking>()
                .HasOne(x => x.Flight)
                .WithMany()
                .HasForeignKey(x => x.FlightId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Booking>()
                .HasOne(x => x.ULD)
                .WithMany()
                .HasForeignKey(x => x.ULDId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<ULD>()
                .HasOne(x => x.Flight)
                .WithMany()
                .HasForeignKey(x => x.FlightId)
                .OnDelete(DeleteBehavior.NoAction);

            //Flight
            modelBuilder.Entity<Flight>()
               .Property(x => x.Status)
               .HasConversion<string>();

            //ULD
            modelBuilder.Entity<ULD>()
               .Property(x => x.Status)
               .HasConversion<string>();

            //CArgotracking
            modelBuilder.Entity<CargoTrackings>()
                .Property(x => x.Status)
                .HasConversion<string>();

            //WarehouseCargo
            modelBuilder.Entity<WarehouseCargo>()
                .Property(x => x.Status)
                .HasConversion<string>();

            base.OnModelCreating(modelBuilder);

          
        }
    }
}