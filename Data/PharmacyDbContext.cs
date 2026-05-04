using Microsoft.EntityFrameworkCore;
using pharmacy.Models;

namespace pharmacy.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    public DbSet<MedicineItem> Medicines => Set<MedicineItem>();
    public DbSet<Symptom> Symptoms => Set<Symptom>();
    public DbSet<MedicineSymptom> MedicineSymptoms => Set<MedicineSymptom>();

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
            entity.Property(x => x.ActiveIngredient).HasMaxLength(150);
            entity.Property(x => x.Dosage).HasMaxLength(100);
            entity.Property(x => x.Form).HasMaxLength(80);
            entity.Property(x => x.Manufacturer).HasMaxLength(150);
            entity.Property(x => x.Category).HasMaxLength(120);
            entity.Property(x => x.Storage).HasMaxLength(200);
            entity.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");

            if (Database.IsSqlServer())
            {
                entity.Property(x => x.PhotoData).HasColumnType("varbinary(max)");
            }
        });

        modelBuilder.Entity<Symptom>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(120);
            entity.Property(x => x.SearchTerms).HasMaxLength(300);
            entity.Property(x => x.Description).HasMaxLength(300);
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<MedicineSymptom>(entity =>
        {
            entity.HasKey(x => new { x.MedicineId, x.SymptomId });
            entity.HasOne(x => x.Medicine)
                .WithMany(x => x.MedicineSymptoms)
                .HasForeignKey(x => x.MedicineId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Symptom)
                .WithMany(x => x.MedicineSymptoms)
                .HasForeignKey(x => x.SymptomId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
