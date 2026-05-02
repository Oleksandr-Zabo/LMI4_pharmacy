using Microsoft.EntityFrameworkCore;
using pharmacy.Models;

namespace pharmacy.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    public DbSet<MedicineItem> Medicines => Set<MedicineItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MedicineItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.MedicineGuid).IsUnique();
            entity.Property(x => x.MedicineGuid).ValueGeneratedNever();
            entity.Property(x => x.Name).HasMaxLength(120);
            entity.Property(x => x.Description).HasMaxLength(300);
            entity.Property(x => x.PhotoContentType).HasMaxLength(100);

            if (Database.IsSqlServer())
            {
                entity.Property(x => x.PhotoData).HasColumnType("varbinary(max)");
            }
            else if (Database.IsSqlite())
            {
                entity.Property(x => x.PhotoData).HasColumnType("BLOB");
            }
        });
    }
}
