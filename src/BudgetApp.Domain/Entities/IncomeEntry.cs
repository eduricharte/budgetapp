using BudgetApp.Domain.Enums;

namespace BudgetApp.Domain.Entities;

public class IncomeEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public decimal Monto { get; set; }
    public DateOnly Fecha { get; set; }
    public IncomeType Tipo { get; set; }

    public Allocation? Allocation { get; set; }
}
