using pharmacy.Models;

namespace pharmacy.Data;

public static class DbInitializer
{
    public static void Seed(PharmacyDbContext db)
    {
        if (db.Medicines.Any())
        {
            return;
        }

        db.Medicines.AddRange(
            new MedicineItem
            {
                Name = "Парацетамол",
                Description = "Таблетки 500 мг",
                Quantity = 120,
                UnitPrice = 38.50m,
                ExpiryDate = DateTime.Today.AddMonths(8)
            },
            new MedicineItem
            {
                Name = "Ібупрофен",
                Description = "Капсули 200 мг",
                Quantity = 85,
                UnitPrice = 61.00m,
                ExpiryDate = DateTime.Today.AddMonths(4)
            },
            new MedicineItem
            {
                Name = "Цитрамон",
                Description = "Таблетки 10 шт",
                Quantity = 60,
                UnitPrice = 29.90m,
                ExpiryDate = DateTime.Today.AddDays(-12)
            },
            new MedicineItem
            {
                Name = "Амоксиклав",
                Description = "Таблетки 875/125 мг",
                Quantity = 24,
                UnitPrice = 312.00m,
                ExpiryDate = DateTime.Today.AddDays(-3)
            },
            new MedicineItem
            {
                Name = "Но-Шпа",
                Description = "Таблетки 40 мг",
                Quantity = 70,
                UnitPrice = 95.00m,
                ExpiryDate = DateTime.Today.AddMonths(10)
            });

        db.SaveChanges();
    }
}
