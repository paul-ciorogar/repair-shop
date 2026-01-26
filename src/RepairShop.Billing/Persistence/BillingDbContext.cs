using Microsoft.EntityFrameworkCore;
using RepairShop.Billing.Entities;

namespace RepairShop.Billing.Persistence;

public class BillingDbContext : DbContext
{
    public BillingDbContext(DbContextOptions<BillingDbContext> options) : base(options)
    {
    }

    public DbSet<BillingRecord> BillingRecords => Set<BillingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BillingRecord>(entity =>
        {
            entity.ToTable("BillingRecords");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TotalCost).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

            entity.HasIndex(e => e.RequestId);
        });
    }
}
