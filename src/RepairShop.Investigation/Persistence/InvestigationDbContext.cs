using Microsoft.EntityFrameworkCore;
using RepairShop.Investigation.Entities;

namespace RepairShop.Investigation.Persistence;

public class InvestigationDbContext : DbContext
{
    public InvestigationDbContext(DbContextOptions<InvestigationDbContext> options) : base(options)
    {
    }

    public DbSet<InvestigationReport> InvestigationReports => Set<InvestigationReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InvestigationReport>(entity =>
        {
            entity.ToTable("InvestigationReports");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.DiagnosticResults).HasMaxLength(4000).IsRequired();

            entity.HasIndex(e => e.RequestId).IsUnique();
        });
    }
}
