using System.ComponentModel.DataAnnotations;

namespace pharmacy.Models;

public class PharmacyOrderItem
{
    public Guid MedicineGuid { get; set; }

    [Required]
    [StringLength(120)]
    public string MedicineName { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Total => Quantity * UnitPrice;
}
