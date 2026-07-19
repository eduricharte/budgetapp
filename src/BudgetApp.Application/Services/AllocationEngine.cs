using BudgetApp.Application.Common;
using BudgetApp.Application.Interfaces;

namespace BudgetApp.Application.Services;

// Motor de cálculo puro: no toca base de datos, no conoce HTTP.
// Reparte el ingreso real entre los items (categorías/deudas) según prioridad.
public class AllocationEngine : IAllocationEngine
{
    public AllocationResult Calculate(decimal ingresoReal, IEnumerable<PriorityItem> items)
    {
        if (ingresoReal <= 0)
            throw new ArgumentException("El ingreso debe ser mayor a cero", nameof(ingresoReal));

        var ordenados = items.OrderBy(i => i.Prioridad).ToList();
        var restante = ingresoReal;
        var planes = new List<PaymentPlan>();

        foreach (var item in ordenados)
        {
            var asignado = Math.Min(item.MontoObjetivo, Math.Max(restante, 0));
            planes.Add(new PaymentPlan(item.Id, item.EsDeuda, asignado));
            restante -= asignado;
        }

        return new AllocationResult(planes, Math.Max(restante, 0));
    }
}
