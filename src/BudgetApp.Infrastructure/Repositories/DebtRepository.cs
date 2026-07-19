using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using BudgetApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BudgetApp.Infrastructure.Repositories;

public class DebtRepository : IDebtRepository
{
    private readonly BudgetDbContext _context;

    public DebtRepository(BudgetDbContext context) => _context = context;

    public async Task<IEnumerable<Debt>> GetActiveAsync(CancellationToken ct)
        => await _context.Debts.Where(d => d.SaldoTotal > 0)
            .OrderBy(d => d.Prioridad).ThenBy(d => d.Orden)
            .ToListAsync(ct);

    public async Task<Debt?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _context.Debts.FindAsync(new object[] { id }, ct);

    public async Task AddAsync(Debt debt, CancellationToken ct)
    {
        await _context.Debts.AddAsync(debt, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Debt debt, CancellationToken ct)
    {
        _context.Debts.Update(debt);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var debt = await _context.Debts.FindAsync(new object[] { id }, ct);
        if (debt is not null)
        {
            _context.Debts.Remove(debt);
            await _context.SaveChangesAsync(ct);
        }
    }
}
