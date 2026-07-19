using BudgetApp.Application.Common;

namespace BudgetApp.Application.Interfaces;

public interface IAllocationEngine
{
    AllocationResult Calculate(decimal ingresoReal, IEnumerable<PriorityItem> items);
}
