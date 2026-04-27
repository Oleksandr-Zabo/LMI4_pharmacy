using System.ComponentModel.DataAnnotations;

namespace pharmacy.Models;

public class OrdersPageViewModel
{
    public IReadOnlyList<PharmacyOrder> Orders { get; set; } = [];

    public string? CustomerNameFilter { get; set; }

    public string? CustomerPhoneFilter { get; set; }

    [Display(Name = "Показати лише не видані")]
    public bool OnlyNotPickedUp { get; set; } = true;
}
