using BudgetApp.Application.DTOs;

namespace BudgetApp.Application.Interfaces;

public interface IAllocationService
{
    Task<AllocationResultDto> CalculateAsync(Guid incomeId, CancellationToken ct);
    Task<AllocationResultDto?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<AllocationSummaryDto>> GetHistoryAsync(CancellationToken ct);
    Task<BalanceDto?> GetBalanceAsync(Guid id, CancellationToken ct);
    Task<BalanceDto> GetGlobalBalanceAsync(CancellationToken ct);
}
