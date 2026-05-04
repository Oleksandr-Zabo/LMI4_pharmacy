using System.ComponentModel.DataAnnotations;

namespace pharmacy.Models;

public class Symptom
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву симптому")]
    [StringLength(120)]
    [Display(Name = "Симптом")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Ключові слова")]
    public string? SearchTerms { get; set; }

    [StringLength(300)]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    public List<MedicineSymptom> MedicineSymptoms { get; set; } = [];
}
