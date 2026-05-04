namespace pharmacy.Models;

public class RecommendedOrderItemViewModel
{
    public string SymptomName { get; set; } = string.Empty;

    public string MedicineName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; } = 1;

    public decimal Total => Quantity * UnitPrice;
}
