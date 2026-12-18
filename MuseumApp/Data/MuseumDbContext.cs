using Microsoft.EntityFrameworkCore;
using MuseumApp.Models;

namespace MuseumApp.Data;

public class MuseumDbContext(DbContextOptions<MuseumDbContext> options) : DbContext(options)
{
    public DbSet<Visitor> Visitors => Set<Visitor>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Exhibition> Exhibitions => Set<Exhibition>();
    public DbSet<Exhibit> Exhibits => Set<Exhibit>();
    public DbSet<ExhibitionExhibit> ExhibitionExhibits => Set<ExhibitionExhibit>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ВІДВІДУВАЧ
        b.Entity<Visitor>(e =>
        {
            e.ToTable("Visitors");
            e.HasKey(x => x.VisitorId);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            e.Property(x => x.RegistrationDate).HasColumnType("timestamp with time zone");
            e.HasIndex(x => x.Email).IsUnique();
        });

        // ПРАЦІВНИК_МУЗЕЮ
        b.Entity<Employee>(e =>
        {
            e.ToTable("Employees");
            e.HasKey(x => x.EmployeeId);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.Property(x => x.Role).HasMaxLength(50).IsRequired();
            e.Property(x => x.Login).HasMaxLength(100).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            e.HasIndex(x => x.Login).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
        });

        // ВИСТАВКА
        b.Entity<Exhibition>(e =>
        {
            e.ToTable("Exhibitions", t =>
            {
                t.HasCheckConstraint("CK_Exhibitions_Capacity", "\"Capacity\" > 0");
                t.HasCheckConstraint("CK_Exhibitions_Period", "\"EndDate\" >= \"StartDate\"");
            });
            e.HasKey(x => x.ExhibitionId);
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasColumnType("text");
            e.Property(x => x.Status).HasMaxLength(30).IsRequired();

            // Працівник 1 : N Виставка ("керує")
            e.HasOne(x => x.Employee)
             .WithMany(x => x.Exhibitions)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ЕКСПОНАТ
        b.Entity<Exhibit>(e =>
        {
            e.ToTable("Exhibits");
            e.HasKey(x => x.ExhibitId);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasColumnType("text");
            e.Property(x => x.Author).HasMaxLength(150).IsRequired();
            e.Property(x => x.Condition).HasMaxLength(50).IsRequired();
            e.Property(x => x.InventoryNumber).HasMaxLength(50).IsRequired();
            e.Property(x => x.PhotoUrl).HasMaxLength(500);
            e.HasIndex(x => x.InventoryNumber).IsUnique();
        });

        // ЕКСПОНАТ_ВИСТАВКИ (складений ключ)
        b.Entity<ExhibitionExhibit>(e =>
        {
            e.ToTable("ExhibitionExhibits", t =>
                t.HasCheckConstraint("CK_ExhibitionExhibits_Period", "\"EndDisplay\" >= \"StartDisplay\""));
            e.HasKey(x => new { x.ExhibitionId, x.ExhibitId });
            e.Property(x => x.Hall).HasMaxLength(100).IsRequired();

            e.HasOne(x => x.Exhibition)
             .WithMany(x => x.ExhibitLinks)
             .HasForeignKey(x => x.ExhibitionId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Exhibit)
             .WithMany(x => x.ExhibitionLinks)
             .HasForeignKey(x => x.ExhibitId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // БРОНЮВАННЯ
        b.Entity<Booking>(e =>
        {
            e.ToTable("Bookings", t => t.HasCheckConstraint("CK_Bookings_Quantity", "\"Quantity\" > 0"));
            e.HasKey(x => x.BookingId);
            e.Property(x => x.BookingDate).HasColumnType("timestamp with time zone");
            e.Property(x => x.Status).HasMaxLength(30).IsRequired();
            e.Property(x => x.TotalPrice).HasPrecision(10, 2);
            e.HasIndex(x => new { x.ExhibitionId, x.VisitDate });

            // Відвідувач 1 : N Бронювання ("створює")
            e.HasOne(x => x.Visitor)
             .WithMany(x => x.Bookings)
             .HasForeignKey(x => x.VisitorId)
             .OnDelete(DeleteBehavior.Restrict);

            // Виставка 1 : N Бронювання ("має бронювання")
            e.HasOne(x => x.Exhibition)
             .WithMany(x => x.Bookings)
             .HasForeignKey(x => x.ExhibitionId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
