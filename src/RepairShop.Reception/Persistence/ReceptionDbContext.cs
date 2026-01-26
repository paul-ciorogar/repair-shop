using Microsoft.EntityFrameworkCore;
using RepairShop.Reception.Entities;

namespace RepairShop.Reception.Persistence;

public class ReceptionDbContext : DbContext
{
    public ReceptionDbContext(DbContextOptions<ReceptionDbContext> options) : base(options)
    {
    }

    public DbSet<ReceptionRecord> ReceptionRecords => Set<ReceptionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReceptionRecord>(entity =>
        {
            entity.ToTable("ReceptionRecords");
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.RequestId).IsUnique();
        });
    }
}
