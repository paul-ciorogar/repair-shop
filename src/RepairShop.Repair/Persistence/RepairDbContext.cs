using Microsoft.EntityFrameworkCore;
using RepairShop.Repair.Entities;

namespace RepairShop.Repair.Persistence;

public class RepairDbContext : DbContext
{
    public RepairDbContext(DbContextOptions<RepairDbContext> options) : base(options)
    {
    }

    public DbSet<RepairRecord> RepairRecords => Set<RepairRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RepairRecord>(entity =>
        {
            entity.ToTable("RepairRecords");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(e => e.RepairNotes).HasMaxLength(4000);

            entity.HasIndex(e => e.RequestId);
        });
    }
}
