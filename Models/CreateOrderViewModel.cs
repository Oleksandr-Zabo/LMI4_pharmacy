namespace pharmacy.Models;

public class CreateOrderViewModel
{
    public PharmacyOrder NewOrder { get; set; } = new()
    {
        OrderedAt = DateTime.Now,
        Status = OrderStatus.Ordered
    };

    public IReadOnlyList<MedicineItem> AvailableMedicines { get; set; } = [];

    public string? MedicineCatalogSearch { get; set; }

    public IReadOnlyList<PharmacyOrder> RecentOrders { get; set; } = [];
}
