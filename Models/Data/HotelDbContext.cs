using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CartelHotelManagement.Models;

namespace CartelHotelManagement.Data
{
    public class HotelDbContext : IdentityDbContext<ApplicationUser>
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options)
            : base(options)
        {
        }

        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique();

            modelBuilder.Entity<RoomType>()
                .Property(r => r.PricePerNight)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Room Types
            modelBuilder.Entity<RoomType>().HasData(
                new RoomType
                {
                    Id = 1,
                    Name = "Standard",
                    Description = "Comfortable standard room.",
                    PricePerNight = 50,
                    Capacity = 2
                },
                new RoomType
                {
                    Id = 2,
                    Name = "Deluxe",
                    Description = "Elegant deluxe room.",
                    PricePerNight = 100,
                    Capacity = 3
                },
                new RoomType
                {
                    Id = 3,
                    Name = "Suite",
                    Description = "Luxury suite.",
                    PricePerNight = 180,
                    Capacity = 5
                }
            );

            // Rooms
            modelBuilder.Entity<Room>().HasData(
                new Room
                {
                    Id = 1,
                    RoomNumber = "101",
                    RoomTypeId = 1,
                    Description = "Standard room on first floor.",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 2,
                    RoomNumber = "102",
                    RoomTypeId = 1,
                    Description = "Standard room on first floor.",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 3,
                    RoomNumber = "201",
                    RoomTypeId = 2,
                    Description = "Deluxe room on second floor.",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 4,
                    RoomNumber = "202",
                    RoomTypeId = 2,
                    Description = "Deluxe room on second floor.",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 5,
                    RoomNumber = "301",
                    RoomTypeId = 3,
                    Description = "Suite on third floor.",
                    IsAvailable = true
                },
                new Room
                {
                    Id = 6,
                    RoomNumber = "302",
                    RoomTypeId = 3,
                    Description = "Suite on third floor.",
                    IsAvailable = true
                }
            );
        }
    }
}