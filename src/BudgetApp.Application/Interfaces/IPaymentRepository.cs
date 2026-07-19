using BudgetApp.Domain.Entities;

namespace BudgetApp.Application.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<Payment>> GetByAllocationIdAsync(Guid allocationId, CancellationToken ct);
    Task UpdateAsync(Payment payment, CancellationToken ct);
}
