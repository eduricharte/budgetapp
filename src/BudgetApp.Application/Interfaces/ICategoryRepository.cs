using BudgetApp.Domain.Entities;

namespace BudgetApp.Application.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetActiveAsync(CancellationToken ct);
    Task<Category?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Category category, CancellationToken ct);
    Task UpdateAsync(Category category, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
