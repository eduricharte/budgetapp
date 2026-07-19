using BudgetApp.Application.DTOs;
using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/debts")]
public class DebtsController : ControllerBase
{
    private readonly IDebtRepository _debtRepo;

    public DebtsController(IDebtRepository debtRepo) => _debtRepo = debtRepo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DebtDto>>> GetAll(CancellationToken ct)
    {
        var debts = await _debtRepo.GetActiveAsync(ct);
        return Ok(debts.Select(ToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DebtDto>> GetById(Guid id, CancellationToken ct)
    {
        var debt = await _debtRepo.GetByIdAsync(id, ct);
        return debt is null ? NotFound() : Ok(ToDto(debt));
    }

    [HttpPost]
    public async Task<ActionResult<DebtDto>> Create([FromBody] CreateDebtRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var debt = new Debt
        {
            Nombre = request.Nombre,
            SaldoTotal = request.SaldoTotal,
            PagoMensual = request.PagoMensual,
            Prioridad = request.Prioridad,
            Orden = request.Orden
        };

        await _debtRepo.AddAsync(debt, ct);
        return CreatedAtAction(nameof(GetById), new { id = debt.Id }, ToDto(debt));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateDebtRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var debt = await _debtRepo.GetByIdAsync(id, ct);
        if (debt is null) return NotFound();

        debt.Nombre = request.Nombre;
        debt.SaldoTotal = request.SaldoTotal;
        debt.PagoMensual = request.PagoMensual;
        debt.Prioridad = request.Prioridad;
        debt.Orden = request.Orden;

        await _debtRepo.UpdateAsync(debt, ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _debtRepo.DeleteAsync(id, ct);
        return NoContent();
    }

    private static DebtDto ToDto(Debt d) => new()
    {
        Id = d.Id,
        Nombre = d.Nombre,
        SaldoTotal = d.SaldoTotal,
        PagoMensual = d.PagoMensual,
        Prioridad = d.Prioridad,
        Orden = d.Orden
    };
}
