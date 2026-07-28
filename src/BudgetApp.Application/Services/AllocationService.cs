using BudgetApp.Application.Common;
using BudgetApp.Application.DTOs;
using BudgetApp.Application.Exceptions;
using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using BudgetApp.Domain.Enums;

namespace BudgetApp.Application.Services;

public class AllocationService : IAllocationService
{
    private readonly IIncomeRepository _incomeRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly IDebtRepository _debtRepo;
    private readonly IAllocationRepository _allocationRepo;
    private readonly IPaymentRepository _paymentRepo;
    private readonly IAllocationEngine _engine;

    public AllocationService(
        IIncomeRepository incomeRepo,
        ICategoryRepository categoryRepo,
        IDebtRepository debtRepo,
        IAllocationRepository allocationRepo,
        IPaymentRepository paymentRepo,
        IAllocationEngine engine)
    {
        _incomeRepo = incomeRepo;
        _categoryRepo = categoryRepo;
        _debtRepo = debtRepo;
        _allocationRepo = allocationRepo;
        _paymentRepo = paymentRepo;
        _engine = engine;
    }

    public async Task<AllocationResultDto> CalculateAsync(Guid incomeId, CancellationToken ct)
    {
        var income = await _incomeRepo.GetByIdAsync(incomeId, ct)
            ?? throw new NotFoundException("Ingreso no encontrado");

        var categorias = (await _categoryRepo.GetActiveAsync(ct)).ToList();
        var deudas = (await _debtRepo.GetActiveAsync(ct)).ToList();

        var items = categorias
            .Select(c => new PriorityItem(c.Id, c.Prioridad, c.MontoObjetivo, EsDeuda: false))
            .Concat(deudas.Select(d => new PriorityItem(d.Id, d.Prioridad, d.PagoMensual, EsDeuda: true)))
            .ToList();

        var ultimaAllocation = await _allocationRepo.GetLastAsync(ct);
        var ingresoEfectivo = income.Monto + (ultimaAllocation?.Sobrante ?? 0);

        var resultado = _engine.Calculate(ingresoEfectivo, items);

        var allocation = new Allocation
        {
            IncomeId = income.Id,
            Fecha = DateOnly.FromDateTime(DateTime.UtcNow),
            Sobrante = resultado.Sobrante
        };

        foreach (var plan in resultado.Planes)
        {
            allocation.Payments.Add(new Payment
            {
                AllocationId = allocation.Id,
                CategoryId = plan.EsDeuda ? null : plan.ItemId,
                DebtId = plan.EsDeuda ? plan.ItemId : null,
                MontoPlaneado = plan.MontoPlaneado,
                Status = PaymentStatus.Pendiente
            });
        }

        await _allocationRepo.SaveAsync(allocation, ct);

        return await MapToDto(allocation, categorias, deudas);
    }

    public async Task<AllocationResultDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var allocation = await _allocationRepo.GetByIdAsync(id, ct);
        if (allocation is null) return null;

        var categorias = (await _categoryRepo.GetActiveAsync(ct)).ToList();
        var deudas = (await _debtRepo.GetActiveAsync(ct)).ToList();
        return await MapToDto(allocation, categorias, deudas);
    }

    public async Task<IEnumerable<AllocationSummaryDto>> GetHistoryAsync(CancellationToken ct)
    {
        var historial = await _allocationRepo.GetHistoryAsync(ct);
        return historial.Select(a => new AllocationSummaryDto
        {
            Id = a.Id,
            Fecha = a.Fecha,
            Ingreso = a.Income?.Monto ?? 0,
            TotalPagado = a.Payments.Where(p => p.Status == PaymentStatus.Pagado)
                                     .Sum(p => p.MontoPagado ?? 0)
        });
    }

    public async Task<BalanceDto?> GetBalanceAsync(Guid id, CancellationToken ct)
    {
        var allocation = await _allocationRepo.GetByIdAsync(id, ct);
        if (allocation is null) return null;

        var disponibleReal = allocation.Payments
            .Where(p => p.Status == PaymentStatus.Pagado)
            .Sum(p => p.MontoPagado ?? 0);

        var comprometido = allocation.Payments
            .Where(p => p.Status == PaymentStatus.Pendiente)
            .Sum(p => p.MontoPlaneado);

        return new BalanceDto
        {
            DisponibleReal = (allocation.Income?.Monto ?? 0) - disponibleReal,
            ComprometidoPendiente = comprometido
        };
    }

    public async Task<BalanceDto> GetGlobalBalanceAsync(CancellationToken ct)
    {
        var allocations = await _allocationRepo.GetHistoryAsync(ct);

        var totalIngresos = allocations.Sum(a => a.Income?.Monto ?? 0);

        var totalPagado = allocations
            .SelectMany(a => a.Payments)
            .Where(p => p.Status == PaymentStatus.Pagado)
            .Sum(p => p.MontoPagado ?? 0);

        var totalComprometido = allocations
            .SelectMany(a => a.Payments)
            .Where(p => p.Status == PaymentStatus.Pendiente)
            .Sum(p => p.MontoPlaneado);

        return new BalanceDto
        {
            DisponibleReal = totalIngresos - totalPagado,
            ComprometidoPendiente = totalComprometido
        };
    }

    private Task<AllocationResultDto> MapToDto(Allocation allocation, List<Category> categorias, List<Debt> deudas)
    {
        var dto = new AllocationResultDto
        {
            AllocationId = allocation.Id,
            Fecha = allocation.Fecha,
            Sobrante = allocation.Sobrante,
            Planes = allocation.Payments.Select(p => new PaymentPlanDto
            {
                PaymentId = p.Id,
                CategoryId = p.CategoryId,
                CategoryNombre = categorias.FirstOrDefault(c => c.Id == p.CategoryId)?.Nombre,
                DebtId = p.DebtId,
                DebtNombre = deudas.FirstOrDefault(d => d.Id == p.DebtId)?.Nombre,
                MontoPlaneado = p.MontoPlaneado,
                MontoPagado = p.MontoPagado,
                Status = (int)p.Status
            }).ToList()
        };
        return Task.FromResult(dto);
    }
}
