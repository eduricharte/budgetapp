using BudgetApp.Domain.Entities;

namespace BudgetApp.Application.Interfaces;

public interface IIncomeRepository
{
    Task<IncomeEntry?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<IncomeEntry>> GetAllAsync(CancellationToken ct);
    Task AddAsync(IncomeEntry income, CancellationToken ct);
}
