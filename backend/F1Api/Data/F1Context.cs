using Microsoft.EntityFrameworkCore;

namespace F1Api.Data;

public class F1Context : DbContext
{
    public F1Context(DbContextOptions<F1Context> options) : base(options)
    {
    }

    public DbSet<CarSetup> CarSetups { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CarSetup>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Team).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Driver).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Suspension).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}