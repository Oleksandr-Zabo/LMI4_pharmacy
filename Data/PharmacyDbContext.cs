using Microsoft.EntityFrameworkCore;
using pharmacy.Models;

namespace pharmacy.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    public DbSet<MedicineItem> Medicines => Set<MedicineItem>();
}
