namespace BudgetApp.Application.Common;

public record PaymentPlan(
    Guid ItemId,
    bool EsDeuda,
    decimal MontoPlaneado
);
