using BudgetApp.Application.DTOs;
using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/income")]
public class IncomeController : ControllerBase
{
    private readonly IIncomeRepository _incomeRepo;

    public IncomeController(IIncomeRepository incomeRepo) => _incomeRepo = incomeRepo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IncomeDto>>> GetAll(CancellationToken ct)
    {
        var ingresos = await _incomeRepo.GetAllAsync(ct);
        return Ok(ingresos.Select(ToDto));
    }

    [HttpPost]
    public async Task<ActionResult<IncomeDto>> Create([FromBody] CreateIncomeRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var income = new IncomeEntry
        {
            Monto = request.Monto,
            Fecha = request.Fecha,
            Tipo = request.Tipo
        };

        await _incomeRepo.AddAsync(income, ct);
        return Ok(ToDto(income));
    }

    private static IncomeDto ToDto(IncomeEntry i) => new()
    {
        Id = i.Id,
        Monto = i.Monto,
        Fecha = i.Fecha,
        Tipo = i.Tipo
    };
}
