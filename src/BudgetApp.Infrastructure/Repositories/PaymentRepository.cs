using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using BudgetApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BudgetApp.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly BudgetDbContext _context;

    public PaymentRepository(BudgetDbContext context) => _context = context;

    public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _context.Payments.FindAsync(new object[] { id }, ct);

    public async Task<IEnumerable<Payment>> GetByAllocationIdAsync(Guid allocationId, CancellationToken ct)
        => await _context.Payments.Where(p => p.AllocationId == allocationId).ToListAsync(ct);

    public async Task UpdateAsync(Payment payment, CancellationToken ct)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync(ct);
    }
}
