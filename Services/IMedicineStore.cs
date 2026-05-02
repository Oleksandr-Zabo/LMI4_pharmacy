using pharmacy.Models;

namespace pharmacy.Services;

public interface IMedicineStore
{
    IReadOnlyList<MedicineItem> GetAll();
    IReadOnlyList<MedicineItem> GetExpired();
    MedicineItem Add(MedicineItem medicine);
    bool DeleteById(int id);
    bool DeleteExpiredById(int id);
    int DeleteAllExpired();
}
