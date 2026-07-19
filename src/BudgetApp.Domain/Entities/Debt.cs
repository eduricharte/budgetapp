namespace BudgetApp.Domain.Entities;

public class Debt
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public decimal SaldoTotal { get; set; }
    public decimal PagoMensual { get; set; }
    public int Prioridad { get; set; }
    public int Orden { get; set; }
    public DateOnly FechaAlta { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
}
