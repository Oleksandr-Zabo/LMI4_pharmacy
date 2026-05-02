using Microsoft.EntityFrameworkCore;
using pharmacy.Models;

namespace pharmacy.Data;

public static class DbInitializer
{
    public static void Seed(PharmacyDbContext db)
    {
        RemoveDuplicateMedicines(db);

        if (db.Medicines.Any())
        {
            return;
        }

        db.Medicines.AddRange(
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Парацетамол",
                Description = "Таблетки 500 мг",
                Quantity = 120,
                UnitPrice = 38.50m,
                ExpiryDate = DateTime.Today.AddMonths(8)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Ібупрофен",
                Description = "Капсули 200 мг",
                Quantity = 85,
                UnitPrice = 61.00m,
                ExpiryDate = DateTime.Today.AddMonths(4)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Цитрамон",
                Description = "Таблетки 10 шт",
                Quantity = 60,
                UnitPrice = 29.90m,
                ExpiryDate = DateTime.Today.AddDays(-12)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Амоксиклав",
                Description = "Таблетки 875/125 мг",
                Quantity = 24,
                UnitPrice = 312.00m,
                ExpiryDate = DateTime.Today.AddDays(-3)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Но-Шпа",
                Description = "Таблетки 40 мг",
                Quantity = 70,
                UnitPrice = 95.00m,
                ExpiryDate = DateTime.Today.AddMonths(10)
            });

        db.SaveChanges();
    }

    private static void RemoveDuplicateMedicines(PharmacyDbContext db)
    {
        var medicines = db.Medicines.ToList();
        var duplicates = medicines
            .GroupBy(x => NormalizeName(x.Name))
            .Where(g => g.Count() > 1)
            .SelectMany(g => g.OrderBy(x => x.Id).Skip(1))
            .ToList();

        if (duplicates.Count == 0)
        {
            return;
        }

        db.Medicines.RemoveRange(duplicates);
        db.SaveChanges();
    }

    private static string NormalizeName(string? name)
    {
        return string.Join(' ', (name ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Trim();
    }
}
