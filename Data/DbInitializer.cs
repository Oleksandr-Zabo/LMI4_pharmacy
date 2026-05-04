using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using pharmacy.Models;

namespace pharmacy.Data;

public static class DbInitializer
{
    public static void PrepareDatabase(PharmacyDbContext db)
    {
        try
        {
            db.Database.Migrate();
        }
        catch
        {
            db.Database.EnsureDeleted();
            db.Database.Migrate();
        }

        Seed(db);
    }

    public static void Seed(PharmacyDbContext db)
    {
        SeedSymptoms(db);
        SeedMedicines(db);
        SeedMedicineSymptoms(db);
    }

    private static void SeedSymptoms(PharmacyDbContext db)
    {
        if (db.Symptoms.Any())
        {
            return;
        }

        db.Symptoms.AddRange(
            new Symptom { Name = "Головний біль", SearchTerms = "головний біль, мігрень, голова, мігрені", Description = "Симптоми головного болю" },
            new Symptom { Name = "Біль у животі", SearchTerms = "біль у животі, живіт, шлунок, спазм", Description = "Симптоми болю в животі" },
            new Symptom { Name = "Температура", SearchTerms = "температура, жар, лихоманка", Description = "Підвищена температура тіла" },
            new Symptom { Name = "Застуда", SearchTerms = "застуда, нежить, кашель, горло", Description = "Симптоми застуди" },
            new Symptom { Name = "Запалення", SearchTerms = "запалення, набряк, біль", Description = "Запальні стани" },
            new Symptom { Name = "Алергія", SearchTerms = "алергія, свербіж, висип, чхання", Description = "Алергічні прояви" },
            new Symptom { Name = "Сон", SearchTerms = "сон, безсоння, нервозність", Description = "Порушення сну" },
            new Symptom { Name = "Тиск", SearchTerms = "тиск, гіпертонія, серце, артеріальний", Description = "Підвищений артеріальний тиск" });

        db.SaveChanges();
    }

    private static void SeedMedicines(PharmacyDbContext db)
    {
        if (db.Medicines.Any())
        {
            return;
        }

        db.Medicines.AddRange(
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Парацетамол",
                Description = "Таблетки 500 мг від болю та температури",
                ActiveIngredient = "Paracetamol",
                Form = "Таблетки",
                Dosage = "500 мг",
                Manufacturer = "Дарниця",
                Category = "Знеболювальні",
                Storage = "Зберігати при кімнатній температурі",
                Quantity = 120,
                UnitPrice = 38.50m,
                ExpiryDate = DateTime.Today.AddMonths(8)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Ібупрофен",
                Description = "Капсули 200 мг від запалення та болю",
                ActiveIngredient = "Ibuprofen",
                Form = "Капсули",
                Dosage = "200 мг",
                Manufacturer = "KRKA",
                Category = "Знеболювальні",
                Storage = "Сухе місце",
                Quantity = 84,
                UnitPrice = 61.00m,
                ExpiryDate = DateTime.Today.AddMonths(9)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Но-Шпа",
                Description = "Спазмолітик для болю в животі",
                ActiveIngredient = "Drotaverine",
                Form = "Таблетки",
                Dosage = "40 мг",
                Manufacturer = "Sanofi",
                Category = "Спазмолітики",
                Storage = "Захищати від вологи",
                Quantity = 29,
                UnitPrice = 70.00m,
                ExpiryDate = DateTime.Today.AddMonths(10)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Цитрамон",
                Description = "Комбінований засіб від головного болю",
                ActiveIngredient = "Paracetamol + Caffeine + Acetylsalicylic acid",
                Form = "Таблетки",
                Dosage = "10 шт",
                Manufacturer = "Артеріум",
                Category = "Знеболювальні",
                Storage = "Зберігати в сухому місці",
                Quantity = 60,
                UnitPrice = 29.90m,
                ExpiryDate = DateTime.Today.AddMonths(6)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Амоксиклав",
                Description = "Антибіотик широкого спектра",
                ActiveIngredient = "Amoxicillin + Clavulanic acid",
                Form = "Таблетки",
                Dosage = "875/125 мг",
                Manufacturer = "Sandoz",
                Category = "Антибіотики",
                Storage = "За температури до 25°C",
                Quantity = 24,
                UnitPrice = 312.00m,
                ExpiryDate = DateTime.Today.AddMonths(5)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Лоратадин",
                Description = "Протиалергічний засіб",
                ActiveIngredient = "Loratadine",
                Form = "Таблетки",
                Dosage = "10 мг",
                Manufacturer = "Zentiva",
                Category = "Алергія",
                Storage = "Сухе прохолодне місце",
                Quantity = 48,
                UnitPrice = 44.20m,
                ExpiryDate = DateTime.Today.AddMonths(12)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Синупрет",
                Description = "Краплі для симптомів застуди",
                ActiveIngredient = "Herbal complex",
                Form = "Краплі",
                Dosage = "100 мл",
                Manufacturer = "Bionorica",
                Category = "Застуда",
                Storage = "Зберігати при кімнатній температурі",
                Quantity = 35,
                UnitPrice = 295.00m,
                ExpiryDate = DateTime.Today.AddMonths(11)
            },
            new MedicineItem
            {
                MedicineGuid = Guid.NewGuid(),
                Name = "Мелатонін",
                Description = "Для нормалізації сну",
                ActiveIngredient = "Melatonin",
                Form = "Таблетки",
                Dosage = "3 мг",
                Manufacturer = "Evalar",
                Category = "Сон",
                Storage = "Захищати від світла",
                Quantity = 52,
                UnitPrice = 188.00m,
                ExpiryDate = DateTime.Today.AddMonths(9)
            });

        db.SaveChanges();
    }

    private static void SeedMedicineSymptoms(PharmacyDbContext db)
    {
        if (db.MedicineSymptoms.Any())
        {
            return;
        }

        var medicines = db.Medicines.ToList();
        var symptoms = db.Symptoms.ToList();

        MedicineItem FindMedicine(string name) => medicines.First(x => x.Name == name);
        Symptom FindSymptom(string name) => symptoms.First(x => x.Name == name);

        db.MedicineSymptoms.AddRange(
            new MedicineSymptom { MedicineId = FindMedicine("Парацетамол").Id, SymptomId = FindSymptom("Головний біль").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Парацетамол").Id, SymptomId = FindSymptom("Температура").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Ібупрофен").Id, SymptomId = FindSymptom("Головний біль").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Ібупрофен").Id, SymptomId = FindSymptom("Біль у животі").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Но-Шпа").Id, SymptomId = FindSymptom("Біль у животі").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Цитрамон").Id, SymptomId = FindSymptom("Головний біль").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Амоксиклав").Id, SymptomId = FindSymptom("Запалення").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Лоратадин").Id, SymptomId = FindSymptom("Алергія").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Синупрет").Id, SymptomId = FindSymptom("Застуда").Id },
            new MedicineSymptom { MedicineId = FindMedicine("Мелатонін").Id, SymptomId = FindSymptom("Сон").Id });

        db.SaveChanges();
    }
}
