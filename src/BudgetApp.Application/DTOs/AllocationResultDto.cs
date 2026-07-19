namespace BudgetApp.Application.DTOs;

public class AllocationResultDto
{
    public Guid AllocationId { get; set; }
    public DateOnly Fecha { get; set; }
    public List<PaymentPlanDto> Planes { get; set; } = new();
    public decimal Sobrante { get; set; }
}

public class PaymentPlanDto
{
    public Guid PaymentId { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryNombre { get; set; }
    public Guid? DebtId { get; set; }
    public string? DebtNombre { get; set; }
    public decimal MontoPlaneado { get; set; }
    public decimal? MontoPagado { get; set; }
    public int Status { get; set; }
}
