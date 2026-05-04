namespace pharmacy.Models;

public class MedicineSymptom
{
    public int MedicineId { get; set; }
    public MedicineItem Medicine { get; set; } = null!;

    public int SymptomId { get; set; }
    public Symptom Symptom { get; set; } = null!;
}
