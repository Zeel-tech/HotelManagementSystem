using Microsoft.EntityFrameworkCore;
using hotelmanagementsystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Room> Rooms { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Room>()
        .Property(r => r.PricePerDay)
        .HasPrecision(18, 2);

    modelBuilder.Entity<Booking>()
        .Property(b => b.TotalAmount)
        .HasPrecision(18, 2);
}
}