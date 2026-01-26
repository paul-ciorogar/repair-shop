using Microsoft.EntityFrameworkCore;
using RepairShop.Return.Entities;

namespace RepairShop.Return.Persistence;

public class ReturnDbContext : DbContext
{
    public ReturnDbContext(DbContextOptions<ReturnDbContext> options) : base(options)
    {
    }

    public DbSet<ReturnRecord> ReturnRecords => Set<ReturnRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReturnRecord>(entity =>
        {
            entity.ToTable("ReturnRecords");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TrackingId).HasMaxLength(100);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

            entity.HasIndex(e => e.RequestId);
        });
    }
}
