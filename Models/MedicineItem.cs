using System.ComponentModel.DataAnnotations;

namespace pharmacy.Models;

public class MedicineItem
{
    public int Id { get; set; }

    public Guid MedicineGuid { get; set; }

    [Required(ErrorMessage = "Вкажіть назву ліків")]
    [StringLength(120)]
    [Display(Name = "Назва")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Опис не може перевищувати 300 символів")]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    [StringLength(150)]
    [Display(Name = "Діюча речовина")]
    public string? ActiveIngredient { get; set; }

    [StringLength(100)]
    [Display(Name = "Форма")]
    public string? Form { get; set; }

    [StringLength(100)]
    [Display(Name = "Дозування")]
    public string? Dosage { get; set; }

    [StringLength(150)]
    [Display(Name = "Виробник")]
    public string? Manufacturer { get; set; }

    [StringLength(120)]
    [Display(Name = "Категорія")]
    public string? Category { get; set; }

    [StringLength(200)]
    [Display(Name = "Умови зберігання")]
    public string? Storage { get; set; }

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

    [Display(Name = "Фото")]
    public byte[]? PhotoData { get; set; }

    [StringLength(100)]
    public string? PhotoContentType { get; set; }

    public List<MedicineSymptom> MedicineSymptoms { get; set; } = [];

    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today;
    public bool HasPhoto => PhotoData is { Length: > 0 };

    public void EnsureGuid()
    {
        if (MedicineGuid == Guid.Empty)
        {
            MedicineGuid = Guid.NewGuid();
        }
    }
}
