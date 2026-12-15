using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ZaZa.Core.Entities;

namespace ZaZa.Infrastructure.Data
{
    public class ZaZaDbContext : DbContext
    {
        public ZaZaDbContext(DbContextOptions<ZaZaDbContext> options) 
            : base(options)
        {
            
        }

        public DbSet<Ride> Rides { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<RideOffer> RideOffers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Passenger - Ride (One-to-Many)
            modelBuilder.Entity<Ride>()
                .HasOne(r => r.Passenger)
                .WithMany(p => p.Rides)
                .HasForeignKey(r => r.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Driver - Ride (One-to-Many, optional)
            modelBuilder.Entity<Ride>()
                .HasOne(r => r.Driver)
                .WithMany(d => d.Rides)
                .HasForeignKey(r => r.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Driver - Vehicle (One-to-Many)
            modelBuilder.Entity<Vehicle>()
                .HasOne(v => v.Driver)
                .WithMany(d => d.Vehicles)
                .HasForeignKey(v => v.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Vehicle - Ride (One-to-Many, optional)
            modelBuilder.Entity<Ride>()
                .HasOne(r => r.Vehicle)
                .WithMany(v => v.Rides)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique vehicle registration
            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.LicensePlate)
                .IsUnique();

            // GPS coordinate precision
            modelBuilder.Entity<Ride>()
                .Property(r => r.PickupLatitude)
                .HasPrecision(8, 6);

            modelBuilder.Entity<Ride>()
                .Property(r => r.PickupLongitude)
                .HasPrecision(9, 6);

            modelBuilder.Entity<Ride>()
                .Property(r => r.DestinationLatitude)
                .HasPrecision(8, 6);

            modelBuilder.Entity<Ride>()
                .Property(r => r.DestinationLongitude)
                .HasPrecision(9, 6);

            // Fare precision
            modelBuilder.Entity<Ride>()
                .Property(r => r.EstimatedFare)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Ride>()
                .Property(r => r.FinalFare)
                .HasPrecision(10, 2);


            //RideOffer - Ride (Many-to-One)
            modelBuilder.Entity<RideOffer>()
                .HasOne(ro => ro.Ride)
                .WithMany(r => r.RideOffers)
                .HasForeignKey(ro => ro.RideId)
                .OnDelete(DeleteBehavior.Restrict);


            //RideOffer - Driver (Many-to-One)
            modelBuilder.Entity<RideOffer>()
                .HasOne(ro => ro.Driver)
                .WithMany(d => d.RideOffers)
                .HasForeignKey(ro => ro.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate offers for the same ride and driver

            modelBuilder.Entity<RideOffer>()
                .HasIndex(ro => new { ro.RideId, ro.DriverId })
                .IsUnique();
        }

    }
}
