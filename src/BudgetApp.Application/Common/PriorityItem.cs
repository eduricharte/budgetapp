namespace BudgetApp.Application.Common;

// Representa algo que compite por dinero en el reparto: una categoría o una deuda.
public record PriorityItem(
    Guid Id,
    int Prioridad,
    decimal MontoObjetivo,
    bool EsDeuda
);
