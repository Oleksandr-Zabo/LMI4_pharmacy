using System.ComponentModel.DataAnnotations;

namespace pharmacy.Models;

public class MedicineItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву ліків")]
    [StringLength(120)]
    [Display(Name = "Назва")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Опис не може перевищувати 300 символів")]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    [Range(0, 100000, ErrorMessage = "Кількість має бути від 0")]
    [Display(Name = "Кількість")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Вкажіть ціну")]
    [Range(0.01, 100000, ErrorMessage = "Ціна має бути більшою за 0")]
    [Display(Name = "Ціна")]
    public decimal? UnitPrice { get; set; }

    [Required(ErrorMessage = "Вкажіть термін придатності")]
    [Display(Name = "Термін придатності")]
    public DateTime? ExpiryDate { get; set; }

    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today;
}
