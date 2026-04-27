using pharmacy.Models;

namespace pharmacy.Services;

public interface IOrderStore
{
    IReadOnlyList<PharmacyOrder> GetAll();
    PharmacyOrder Add(PharmacyOrder order);
    bool MarkPickedUp(int orderId);
}
