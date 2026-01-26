using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Entities;

namespace RepairShop.Request.Persistence;

public class RequestDbContext : DbContext
{
    public RequestDbContext(DbContextOptions<RequestDbContext> options) : base(options)
    {
    }

    public DbSet<RepairRequest> Requests => Set<RepairRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RepairRequest>(entity =>
        {
            entity.ToTable("Requests");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.DeviceTypeName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DeviceModel).HasMaxLength(200).IsRequired();
            entity.Property(e => e.DeviceSerialNumber).HasMaxLength(100);
            entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ClientEmail).HasMaxLength(200).IsRequired();
            entity.Property(e => e.ClientPhone).HasMaxLength(50);
            entity.Property(e => e.ClientAddress).HasMaxLength(500);
            entity.Property(e => e.ClientCountry).HasMaxLength(100);
            entity.Property(e => e.IssueDescription).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

            entity.HasIndex(e => e.ClientEmail);
            entity.HasIndex(e => e.Status);
        });
    }
}
