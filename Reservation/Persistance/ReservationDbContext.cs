using Microsoft.EntityFrameworkCore;
using Reservation.Domain.Entites;
using Reservation.Domain.Entites.Employees;
using Reservation.Domain.Entites.Guest;
using Reservation.Domain.Entites.Option;
using Reservation.Domain.Entites.Order;
using Reservation.Domain.Entites.Payment;
using Reservation.Domain.Entites.Resevation;
using Reservation.Domain.Entites.Room;
using Reservation.Domain.Entites.User;

namespace Reservation.Persistance
{
    public class ReservationDbContext : DbContext
    {
        public ReservationDbContext(DbContextOptions<ReservationDbContext> options) : base(options) { }

        public DbSet<Users> Users => Set<Users>();
        public DbSet<Guests> Guests => Set<Guests>();
        public DbSet<Employees> Employees => Set<Employees>();
        public DbSet<RoomTypes> RoomTypes => Set<RoomTypes>();
        public DbSet<Rooms> Rooms => Set<Rooms>();
        public DbSet<Reservations> Reservations => Set<Reservations>();
        public DbSet<ReservationRooms> ReservationRooms => Set<ReservationRooms>();
        public DbSet<Orders> Orders => Set<Orders>();
        public DbSet<OrderItems> OrderItems => Set<OrderItems>();
        public DbSet<Options> Options => Set<Options>();
        public DbSet<Payments> Payments => Set<Payments>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>().UseTptMappingStrategy();
            modelBuilder.Entity<Users>().ToTable("Users");
            modelBuilder.Entity<Guests>().ToTable("Guests");
            modelBuilder.Entity<Employees>().ToTable("Employees");

            modelBuilder.Entity<Users>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
                e.Property(x => x.Lastname).HasMaxLength(100).IsRequired();
                e.Property(x => x.NationalCode).HasMaxLength(20).IsRequired();
                e.Property(x => x.Email).HasMaxLength(256);
                e.Property(x => x.Phone).HasMaxLength(30);
                e.HasIndex(x => x.NationalCode).IsUnique();
            });

            modelBuilder.Entity<Guests>(e =>
            {
                e.Property(x => x.PassportNumber).HasMaxLength(30);
                e.Property(x => x.Nationality).HasMaxLength(80);
            });

            modelBuilder.Entity<Employees>(e =>
            {
                e.Property(x => x.PersonnelCode).HasMaxLength(30).IsRequired();
                e.HasIndex(x => x.PersonnelCode).IsUnique();
                e.Property(x => x.EducationType).HasConversion<int>();
                e.Property(x => x.Position).HasConversion<int>();
            });

            modelBuilder.Entity<RoomTypes>(e =>
            {
                e.ToTable("RoomTypes");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(80).IsRequired();
                e.Property(x => x.Description).HasMaxLength(500);
                e.Property(x => x.BasePrice).HasPrecision(18, 2);
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Rooms>(e =>
            {
                e.ToTable("Rooms");
                e.HasKey(x => x.Id);
                e.Property(x => x.RoomNumber).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.RoomNumber).IsUnique();
                e.HasOne(x => x.RoomType).WithMany(x => x.Rooms).HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Reservations>(e =>
            {
                e.ToTable("Reservations");
                e.HasKey(x => x.Id);
                e.Property(x => x.ReservationCode).HasMaxLength(40).IsRequired();
                e.HasIndex(x => x.ReservationCode).IsUnique();
                e.Property(x => x.TotalAmount).HasPrecision(18, 2);
                e.Property(x => x.Status).HasConversion<int>();
                e.Property(x => x.Notes).HasMaxLength(1000);
                e.HasOne(x => x.Guest).WithMany(x => x.Reservations).HasForeignKey(x => x.GuestId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Employee).WithMany(x => x.RegisteredReservations).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_Reservations_DateRange", "[CheckOutDate] > [CheckInDate]"));
            });

            modelBuilder.Entity<ReservationRooms>(e =>
            {
                e.ToTable("ReservationRooms");
                e.HasKey(x => x.Id);
                e.Property(x => x.PricePerNight).HasPrecision(18, 2);
                e.HasIndex(x => new { x.ReservationId, x.RoomId }).IsUnique();
                e.HasOne(x => x.Reservation).WithMany(x => x.ReservationRooms).HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Room).WithMany(x => x.ReservationRooms).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Orders>(e =>
            {
                e.ToTable("Orders");
                e.HasKey(x => x.Id);
                e.Property(x => x.TotalAmount).HasPrecision(18, 2);
                e.Property(x => x.Status).HasConversion<int>();
                e.HasOne(x => x.Reservation).WithMany(x => x.Orders).HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Employee).WithMany(x => x.RegisteredOrders).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Options>(e =>
            {
                e.ToTable("Options");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(120).IsRequired();
                e.Property(x => x.Description).HasMaxLength(500);
                e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            });

            modelBuilder.Entity<OrderItems>(e =>
            {
                e.ToTable("OrderItems");
                e.HasKey(x => x.Id);
                e.Property(x => x.UnitPrice).HasPrecision(18, 2);
                e.HasOne(x => x.Order).WithMany(x => x.Items).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Option).WithMany(x => x.OrderItems).HasForeignKey(x => x.OptionId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payments>(e =>
            {
                e.ToTable("Payments");
                e.HasKey(x => x.Id);
                e.Property(x => x.Amount).HasPrecision(18, 2);
                e.Property(x => x.Method).HasConversion<int>();
                e.Property(x => x.Status).HasConversion<int>();
                e.Property(x => x.TrackingCode).HasMaxLength(100);
                e.HasOne(x => x.Reservation).WithMany(x => x.Payments).HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
