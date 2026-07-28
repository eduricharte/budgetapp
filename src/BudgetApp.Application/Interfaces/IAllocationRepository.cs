using BudgetApp.Domain.Entities;

namespace BudgetApp.Application.Interfaces;

public interface IAllocationRepository
{
    Task<Allocation?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Allocation?> GetLastAsync(CancellationToken ct);
    Task<IEnumerable<Allocation>> GetHistoryAsync(CancellationToken ct);
    Task SaveAsync(Allocation allocation, CancellationToken ct);
}
