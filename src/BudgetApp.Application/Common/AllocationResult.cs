namespace BudgetApp.Application.Common;

public record AllocationResult(
    List<PaymentPlan> Planes,
    decimal Sobrante
);
