namespace BudgetApp.Application.DTOs;

public class AllocationSummaryDto
{
    public Guid Id { get; set; }
    public DateOnly Fecha { get; set; }
    public decimal Ingreso { get; set; }
    public decimal TotalPagado { get; set; }
}
