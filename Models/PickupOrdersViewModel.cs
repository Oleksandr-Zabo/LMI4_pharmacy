namespace pharmacy.Models;

public class PickupOrdersViewModel
{
    public IReadOnlyList<PharmacyOrder> Orders { get; set; } = [];

    public IReadOnlyList<PharmacyOrder> PickedUpOrders { get; set; } = [];

    public string? CustomerNameFilter { get; set; }

    public string? CustomerPhoneFilter { get; set; }
}
