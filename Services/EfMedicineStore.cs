using Microsoft.EntityFrameworkCore;
using pharmacy.Data;
using pharmacy.Models;

namespace pharmacy.Services;

public class EfMedicineStore : IMedicineStore
{
    private readonly PharmacyDbContext _db;

    public EfMedicineStore(PharmacyDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<MedicineItem> GetAll() => _db.Medicines
        .AsNoTracking()
        .OrderBy(x => x.Name)
        .ToList();

    public IReadOnlyList<MedicineItem> GetExpired() => _db.Medicines
        .AsNoTracking()
        .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value < DateTime.Today)
        .OrderBy(x => x.ExpiryDate)
        .ToList();

    public MedicineItem Add(MedicineItem medicine)
    {
        medicine.EnsureGuid();
        _db.Medicines.Add(medicine);
        _db.SaveChanges();
        return medicine;
    }

    public bool DeleteById(int id)
    {
        var medicine = _db.Medicines.FirstOrDefault(x => x.Id == id);
        if (medicine is null)
        {
            return false;
        }

        _db.Medicines.Remove(medicine);
        _db.SaveChanges();
        return true;
    }

    public bool DeleteExpiredById(int id)
    {
        var medicine = _db.Medicines.FirstOrDefault(x =>
            x.Id == id && x.ExpiryDate.HasValue && x.ExpiryDate.Value < DateTime.Today);

        if (medicine is null)
        {
            return false;
        }

        _db.Medicines.Remove(medicine);
        _db.SaveChanges();
        return true;
    }

    public int DeleteAllExpired()
    {
        var expiredMedicines = _db.Medicines
            .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value < DateTime.Today)
            .ToList();

        if (expiredMedicines.Count == 0)
        {
            return 0;
        }

        _db.Medicines.RemoveRange(expiredMedicines);
        _db.SaveChanges();
        return expiredMedicines.Count;
    }
}
