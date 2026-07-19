using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using BudgetApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BudgetApp.Infrastructure.Repositories;

public class IncomeRepository : IIncomeRepository
{
    private readonly BudgetDbContext _context;

    public IncomeRepository(BudgetDbContext context) => _context = context;

    public async Task<IncomeEntry?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _context.IncomeEntries.FindAsync(new object[] { id }, ct);

    public async Task<IEnumerable<IncomeEntry>> GetAllAsync(CancellationToken ct)
        => await _context.IncomeEntries.OrderByDescending(i => i.Fecha).ToListAsync(ct);

    public async Task AddAsync(IncomeEntry income, CancellationToken ct)
    {
        await _context.IncomeEntries.AddAsync(income, ct);
        await _context.SaveChangesAsync(ct);
    }
}
