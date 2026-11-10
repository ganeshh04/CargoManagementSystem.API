using CargoManagementSystem.API.Common.Models;
using CargoManagementSystem.API.Modules.AircraftLoadingZoneManagement.Models;
using CargoManagementSystem.API.Modules.AircraftMaster.Models;
using CargoManagementSystem.API.Modules.AirportMaster.Models;
using CargoManagementSystem.API.Modules.Authentication.Models;
using CargoManagementSystem.API.Modules.AWBManagement.Models;
using CargoManagementSystem.API.Modules.Bookings.Models;
using CargoManagementSystem.API.Modules.CargoAcceptanceManagement.Models;
using CargoManagementSystem.API.Modules.CargoTracking.Models;
using CargoManagementSystem.API.Modules.CustomerManagement.Models;
using CargoManagementSystem.API.Modules.DangerousGoods.Models;
using CargoManagementSystem.API.Modules.FlightManagement.Models;
using CargoManagementSystem.API.Modules.FlightPlanner.Models;
using CargoManagementSystem.API.Modules.InvoiceManagement.Models;
using CargoManagementSystem.API.Modules.Notifications.Models;
using CargoManagementSystem.API.Modules.PaymentManagement.Models;
using CargoManagementSystem.API.Modules.PricingManagement.Models;
using CargoManagementSystem.API.Modules.RouteManagement.Models;
using CargoManagementSystem.API.Modules.ShipperConsigneeManagement.Models;
using CargoManagementSystem.API.Modules.SpecialCargoManagement.Models;
using CargoManagementSystem.API.Modules.ULDManagement.Models;
using CargoManagementSystem.API.Modules.ULDPositionAssignment.Models;
using CargoManagementSystem.API.Modules.Warehouse.Models;
using CargoManagementSystem.API.Modules.WeightBalanceManagement.Models;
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

        // ── DbSets ────────────────────────────────────────────────
        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<ULD> ULDs { get; set; }
        public DbSet<CargoTrackings> CargoTrackings { get; set; }
        public DbSet<WarehouseCargo> WarehouseCargos { get; set; }
        public DbSet<AWB> AWBs { get; set; }
        public DbSet<FlightPlan> FlightPlans { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<CargoRoute> CargoRoutes { get; set; }
        public DbSet<Airport> Airports { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ShipperConsignee> ShipperConsignees { get; set; }
        public DbSet<CargoAcceptance> CargoAcceptances { get; set; }
        public DbSet<DangerousGood> DangerousGoods { get; set; }
        public DbSet<SpecialCargo> SpecialCargos { get; set; }
        public DbSet<Pricing> Pricings { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<AircraftLoadingZone> AircraftLoadingZones { get; set; }
        public DbSet<WeightBalance> WeightBalances { get; set; }
        public DbSet<ULDPosition> ULDPositions { get; set; }
        public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; }
        public DbSet<BookingCommandLog> BookingCommandLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── User ──────────────────────────────────────────────
            modelBuilder.Entity<User>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(x => x.UserRole)
                .HasConversion<string>();

            // ── Aircraft ──────────────────────────────────────────
            // ✅ NEW: Unique index on registration number
            modelBuilder.Entity<Aircraft>()
                .HasIndex(x => x.RegistrationNumber)
                .IsUnique();

            // ── Airport ───────────────────────────────────────────
            // ✅ NEW: Unique index on IATA airport code
            modelBuilder.Entity<Airport>()
                .HasIndex(x => x.AirportCode)
                .IsUnique();

            // ── Customer ──────────────────────────────────────────
            // ✅ NEW: Unique index on email
            modelBuilder.Entity<Customer>()
                .HasIndex(x => x.Email)
                .IsUnique();

            // ── Booking ───────────────────────────────────────────
            // Store enum as string in DB
            modelBuilder.Entity<Booking>()
                .Property(x => x.BookingStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Booking>()
    .Property(x => x.ShippingSpeed)
    .HasConversion<string>();
            // ── Booking indexes ───────────────────────────────────────────
            modelBuilder.Entity<Booking>(entity =>
            {
                // Most-queried filter — staff filter by status constantly
                entity.HasIndex(x => x.BookingStatus)
                      .HasDatabaseName("IX_Bookings_Status");

                // AWB lookup — public tracking, invoice generation, ops search
                // Unique because no two bookings share an AWB
                entity.HasIndex(x => x.AWBNumber)
                      .IsUnique()
                      .HasDatabaseName("IX_Bookings_AWBNumber");

                // Customer history queries
                entity.HasIndex(x => x.CustomerId)
                      .HasDatabaseName("IX_Bookings_CustomerId");

                // Flight manifest queries — which bookings are on this flight?
                entity.HasIndex(x => x.FlightId)
                      .HasDatabaseName("IX_Bookings_FlightId");

                // Composite index — status + date together
                // Used by: "show me all Pending bookings from this week"
                // A composite index is faster than two separate indexes here
                // because Postgres can satisfy both conditions in one index scan
                entity.HasIndex(x => new { x.BookingStatus, x.BookingDate })
                      .HasDatabaseName("IX_Bookings_Status_Date");

                //entity.UseXminAsConcurrencyToken();
                entity.Property(b => b.RowVersion)
                    .HasColumnName("xmin")
                    .HasColumnType("xid")
                    .ValueGeneratedOnAddOrUpdate()
                    .IsConcurrencyToken();
            });

            // Booking → User
            modelBuilder.Entity<Booking>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Booking → Flight (no cascade delete)
            modelBuilder.Entity<Booking>()
                .HasOne(x => x.Flight)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.FlightId)
                .OnDelete(DeleteBehavior.NoAction);

            // Booking → ULD (no cascade delete)
            modelBuilder.Entity<Booking>()
                .HasOne(x => x.ULD)
                .WithMany()
                .HasForeignKey(x => x.ULDId)
                .OnDelete(DeleteBehavior.NoAction);

            // Booking → Customer (restrict delete)
            modelBuilder.Entity<Booking>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking → Pricing (1-to-1)
            modelBuilder.Entity<Booking>()
                .HasOne(x => x.Pricing)
                .WithOne(x => x.Booking)
                .HasForeignKey<Pricing>(x => x.BookingId);

            // ── Flight ────────────────────────────────────────────
            modelBuilder.Entity<Flight>()
                .Property(x => x.Status)
                .HasConversion<string>();
            // ── Flight ────────────────────────────────────────────
            // ✅ ADD: Unique index - no duplicate flight on same date
            modelBuilder.Entity<Flight>()
                .HasIndex(x => new { x.FlightNumber, x.DepartureTime })
                .IsUnique();

            // ✅ ADD: Flight → Aircraft relationship
            modelBuilder.Entity<Flight>()
                .HasOne(x => x.Aircraft)
                .WithMany()
                .HasForeignKey(x => x.AircraftId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Flight: optimistic concurrency via Postgres xmin ──
            modelBuilder.Entity<Flight>(entity =>
            {
                entity.Property(f => f.RowVersion)
                    .HasColumnName("xmin")
                    .HasColumnType("xid")
                    .ValueGeneratedOnAddOrUpdate()
                    .IsConcurrencyToken();
            });
            // ── ULD ───────────────────────────────────────────────
            modelBuilder.Entity<ULD>()
                .HasOne(x => x.Flight)
                .WithMany(x => x.ULDs)
                .HasForeignKey(x => x.FlightId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ULD>()
                .Property(x => x.Status)
                .HasConversion<string>();


            // Loading Zone → Flight
            modelBuilder.Entity<AircraftLoadingZone>()
                .HasOne(x => x.Flight)
                .WithMany()
                .HasForeignKey(x => x.FlightId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique zone per flight
            modelBuilder.Entity<AircraftLoadingZone>()
                .HasIndex(x => new { x.FlightId, x.Zone })
                .IsUnique();

            // ── CargoTracking ─────────────────────────────────────
            modelBuilder.Entity<CargoTrackings>()
                .Property(x => x.Status)
                .HasConversion<string>();

            // ── WarehouseCargo ────────────────────────────────────
            modelBuilder.Entity<WarehouseCargo>()
                .Property(x => x.Status)
                .HasConversion<string>();

            // ── AWB ───────────────────────────────────────────────
            modelBuilder.Entity<AWB>()
                .Property(x => x.Status)
                .HasConversion<string>();

            // ── CargoAcceptance ───────────────────────────────────
            modelBuilder.Entity<CargoAcceptance>()
                .Property(x => x.Status)
                .HasConversion<string>();

            // ── DangerousGood ─────────────────────────────────────
            modelBuilder.Entity<DangerousGood>()
                .Property(x => x.Classification)
                .HasConversion<string>();

            // ── SpecialCargo ──────────────────────────────────────
            modelBuilder.Entity<SpecialCargo>()
                .Property(x => x.CargoType)
                .HasConversion<string>();

            // ── Invoice ───────────────────────────────────────────
            modelBuilder.Entity<Invoice>()
                .Property(x => x.Status)
                .HasConversion<string>();

            // ── Payment ───────────────────────────────────────────
            modelBuilder.Entity<Payment>()
                .Property(x => x.Method)
                .HasConversion<string>();

            // ── ULDPosition ───────────────────────────────────────
            modelBuilder.Entity<ULDPosition>()
                .Property(x => x.Position)
                .HasConversion<string>();
            // ── IdempotencyRecord ─────────────────────────────────
            modelBuilder.Entity<IdempotencyRecord>(entity =>
            {
                entity.HasKey(e => e.Key);
                entity.Property(e => e.Key).HasMaxLength(200);
                entity.Property(e => e.RequestHash).IsRequired().HasMaxLength(64); // SHA256 hex
                entity.Property(e => e.Response).HasColumnType("text");
                entity.Property(e => e.StatusCode).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.ExpiresAt).IsRequired();
                entity.HasIndex(e => e.ExpiresAt); // for cleanup job scan
            });

            // ── BookingCommandLog ─────────────────────────────────
            modelBuilder.Entity<BookingCommandLog>(entity =>
            {
                entity.Property(x => x.PreviousStatus).HasConversion<string>();
                entity.Property(x => x.CommandType).IsRequired().HasMaxLength(50);
                entity.HasIndex(x => new { x.BookingId, x.CommandType });
            });
            base.OnModelCreating(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }
    }
}