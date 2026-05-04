namespace pharmacy.Models;

public class VoiceOrderViewModel
{
    public string? RecognizedText { get; set; }

    public string? NormalizedText { get; set; }

    public IReadOnlyList<Symptom> MatchedSymptoms { get; set; } = [];

    public IReadOnlyList<MedicineItem> SuggestedMedicines { get; set; } = [];

    public string? SelectedMedicineName { get; set; }
}
