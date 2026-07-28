using BudgetApp.Application.DTOs;
using BudgetApp.Application.Exceptions;
using BudgetApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/allocations")]
public class AllocationsController : ControllerBase
{
    private readonly IAllocationService _allocationService;

    public AllocationsController(IAllocationService allocationService) => _allocationService = allocationService;

    [HttpPost("calculate")]
    public async Task<ActionResult<AllocationResultDto>> Calculate(
        [FromBody] CalculateAllocationRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var resultado = await _allocationService.CalculateAsync(request.IncomeId, ct);
            return Ok(resultado);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AllocationResultDto>> GetById(Guid id, CancellationToken ct)
    {
        var resultado = await _allocationService.GetByIdAsync(id, ct);
        return resultado is null ? NotFound() : Ok(resultado);
    }

    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<AllocationSummaryDto>>> GetHistory(CancellationToken ct)
    {
        return Ok(await _allocationService.GetHistoryAsync(ct));
    }

    [HttpGet("{id}/balance")]
    public async Task<ActionResult<BalanceDto>> GetBalance(Guid id, CancellationToken ct)
    {
        var balance = await _allocationService.GetBalanceAsync(id, ct);
        return balance is null ? NotFound() : Ok(balance);
    }

    [HttpGet("balance")]
    public async Task<ActionResult<BalanceDto>> GetGlobalBalance(CancellationToken ct)
    {
        return Ok(await _allocationService.GetGlobalBalanceAsync(ct));
    }
}
