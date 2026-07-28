using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using BudgetApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BudgetApp.Infrastructure.Repositories;

public class AllocationRepository : IAllocationRepository
{
    private readonly BudgetDbContext _context;

    public AllocationRepository(BudgetDbContext context) => _context = context;

    public async Task<Allocation?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _context.Allocations
            .Include(a => a.Income)
            .Include(a => a.Payments)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<Allocation?> GetLastAsync(CancellationToken ct)
        => await _context.Allocations
            .OrderByDescending(a => a.CreatedAtUtc)
            .FirstOrDefaultAsync(ct);

    public async Task<IEnumerable<Allocation>> GetHistoryAsync(CancellationToken ct)
        => await _context.Allocations
            .Include(a => a.Income)
            .Include(a => a.Payments)
            .OrderByDescending(a => a.Fecha)
            .ToListAsync(ct);

    public async Task SaveAsync(Allocation allocation, CancellationToken ct)
    {
        await _context.Allocations.AddAsync(allocation, ct);
        await _context.SaveChangesAsync(ct);
    }
}
