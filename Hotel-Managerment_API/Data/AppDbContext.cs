using HotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<HotelService> HotelServices => Set<HotelService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasIndex(r => r.RoomNumber).IsUnique();
            entity.Property(r => r.Status).HasDefaultValue("Available");
        });

        modelBuilder.Entity<Guest>(entity =>
        {
            entity.HasIndex(g => g.PassportOrIdNo).IsUnique();
            entity.Property(g => g.IsVip).HasDefaultValue(false);
        });

        modelBuilder.Entity<HotelService>(entity =>
        {
            entity.HasIndex(s => s.Name).IsUnique();
            entity.Property(s => s.IsActive).HasDefaultValue(true);
        });
    }
}
