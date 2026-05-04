namespace pharmacy.Models;

public class VoiceOrderViewModel
{
    public string? RecognizedText { get; set; }

    public string? NormalizedText { get; set; }

    public IReadOnlyList<Symptom> MatchedSymptoms { get; set; } = [];

    public IReadOnlyList<MedicineItem> SuggestedMedicines { get; set; } = [];

    public IReadOnlyList<RecommendedOrderItemViewModel> RecommendedOrderItems { get; set; } = [];

    public string? SelectedMedicineName { get; set; }

    public string? SuggestedPrompt { get; set; }

    public decimal RecommendedOrderTotal => RecommendedOrderItems.Sum(x => x.Total);

    public string? MedicineRecognizedText { get; set; }

    public string? MedicineNormalizedText { get; set; }

    public string? MedicineSuggestedPrompt { get; set; }

    public IReadOnlyList<MedicineItem> MedicineMatches { get; set; } = [];

    public IReadOnlyList<PharmacyOrderItem> MedicineOrderItems { get; set; } = [];

    public PharmacyOrder? CreatedMedicineOrder { get; set; }

    public int MedicineQuantity { get; set; } = 1;

    public decimal MedicineOrderTotal => MedicineOrderItems.Sum(x => x.Total);

    public string? MedicineOrderError { get; set; }

    public decimal CreatedMedicineOrderTotal => CreatedMedicineOrder?.Total ?? 0m;
}
