using Core.Models;
using Core.Extension;
using Microsoft.EntityFrameworkCore;

namespace Core
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<KeyCard> KeyCards { get; set; }
        public DbSet<Cleaning> Cleanings { get; set; }
        public DbSet<WorkShift> WorkShifts { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
        
        public DbSet<ConferenceHall> ConferenceHalls { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ReservationService> ReservationServices { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var cnstring = "Server=LOQ;Database=HotelSystemDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
            optionsBuilder.UseSqlServer(cnstring);
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Room>()
                .Property(e => e.PricePerDay)
                .HasColumnType("decimal(18,2)");

                modelBuilder.Entity<Payment>()
                     .Property(e => e.Amount)
                     .HasColumnType("decimal(18,2)");
            
                 modelBuilder.Entity<ConferenceHall>()
                     .Property(e => e.RentalCost)
                     .HasColumnType("decimal(18,2)");

                 modelBuilder.Entity<Service>()
                     .Property(e => e.Price)
                     .HasColumnType("decimal(18,2)");


            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Seed();
        }
    }
}
