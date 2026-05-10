using EventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Data;

/// <summary>
/// EF Core database context. SQLite-backed. No Identity tables — auth is hand-rolled.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Event> Events => Set<Event>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
        });

        builder.Entity<Event>(entity =>
        {
            entity.ToTable("Events");
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => e.OwnerId);

            entity.Property(e => e.Title).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(200).IsRequired();

            entity.HasOne(e => e.Owner)
                  .WithMany(u => u.Events)
                  .HasForeignKey(e => e.OwnerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
