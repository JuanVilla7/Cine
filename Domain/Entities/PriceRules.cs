namespace Domain.Entities;

public class PriceRule
{
    public int Id { get; set; }
    public string Concept { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public decimal FlatAmount { get; set; }
}