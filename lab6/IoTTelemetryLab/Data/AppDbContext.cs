using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Контекст бази даних EF Core, сконфігурований через DI-контейнер.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Device> Devices => Set<Device>();
    public DbSet<TelemetryRecord> Records => Set<TelemetryRecord>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>()
            .Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<TelemetryRecord>()
            .Property(r => r.Room)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<TelemetryRecord>()
            .HasOne(r => r.Device)
            .WithMany(d => d.Records)
            .HasForeignKey(r => r.DeviceId);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.UserName).IsRequired().HasMaxLength(50);
            entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
            entity.Property(u => u.Scope).HasMaxLength(200);
            entity.HasIndex(u => u.UserName).IsUnique();
        });
    }
}