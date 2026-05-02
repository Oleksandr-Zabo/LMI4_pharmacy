using System.ComponentModel.DataAnnotations;

namespace pharmacy.Models;

public class PharmacyOrder
{
    public int Id { get; set; }

    public Guid OrderGuid { get; set; }

    [Required(ErrorMessage = "Вкажіть ім’я клієнта")]
    [StringLength(100)]
    [Display(Name = "Ім’я клієнта")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть номер телефону")]
    [StringLength(30)]
    [Display(Name = "Номер телефону")]
    public string CustomerPhone { get; set; } = string.Empty;

    public DateTime OrderedAt { get; set; }

    public OrderStatus Status { get; set; }

    public List<PharmacyOrderItem> Items { get; set; } = [];

    public decimal Total => Items.Sum(x => x.Total);

    public string MedicinesSummary => string.Join(", ", Items.Select(x => $"{x.MedicineName} x{x.Quantity}"));

    public void EnsureGuid()
    {
        if (OrderGuid == Guid.Empty)
        {
            OrderGuid = Guid.NewGuid();
        }
    }
}
