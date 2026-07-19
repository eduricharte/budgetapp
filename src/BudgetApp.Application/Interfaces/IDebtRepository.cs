using BudgetApp.Domain.Entities;

namespace BudgetApp.Application.Interfaces;

public interface IDebtRepository
{
    Task<IEnumerable<Debt>> GetActiveAsync(CancellationToken ct);
    Task<Debt?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Debt debt, CancellationToken ct);
    Task UpdateAsync(Debt debt, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
