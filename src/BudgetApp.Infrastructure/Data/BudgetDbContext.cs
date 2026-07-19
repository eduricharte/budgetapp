using BudgetApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BudgetApp.Infrastructure.Data;

public class BudgetDbContext : DbContext
{
    public BudgetDbContext(DbContextOptions<BudgetDbContext> options) : base(options) { }

    public DbSet<IncomeEntry> IncomeEntries => Set<IncomeEntry>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Debt> Debts => Set<Debt>();
    public DbSet<Allocation> Allocations => Set<Allocation>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Payment>(entity =>
        {
            entity.Property(p => p.MontoPlaneado).HasColumnType("decimal(10,2)");
            entity.Property(p => p.MontoPagado).HasColumnType("decimal(10,2)");

            entity.HasOne(p => p.Allocation)
                  .WithMany(a => a.Payments)
                  .HasForeignKey(p => p.AllocationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Category)
                  .WithMany()
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Debt)
                  .WithMany()
                  .HasForeignKey(p => p.DebtId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Debt>().Property(d => d.SaldoTotal).HasColumnType("decimal(10,2)");
        builder.Entity<Debt>().Property(d => d.PagoMensual).HasColumnType("decimal(10,2)");
        builder.Entity<Category>().Property(c => c.MontoObjetivo).HasColumnType("decimal(10,2)");
        builder.Entity<IncomeEntry>().Property(i => i.Monto).HasColumnType("decimal(10,2)");

        builder.Entity<Allocation>()
            .HasOne(a => a.Income)
            .WithOne(i => i.Allocation)
            .HasForeignKey<Allocation>(a => a.IncomeId);
    }
}
