namespace BudgetApp.Domain.Entities;

public class Allocation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid IncomeId { get; set; }
    public IncomeEntry? Income { get; set; }
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public decimal Sobrante { get; set; }

    public List<Payment> Payments { get; set; } = new();
}
