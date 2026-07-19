using BudgetApp.Domain.Enums;

namespace BudgetApp.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid AllocationId { get; set; }
    public Allocation? Allocation { get; set; }

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

    public Guid? DebtId { get; set; }
    public Debt? Debt { get; set; }

    public decimal MontoPlaneado { get; set; }
    public decimal? MontoPagado { get; set; }
    public DateOnly? FechaPago { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pendiente;
}
