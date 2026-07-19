using BudgetApp.Application.DTOs;
using BudgetApp.Application.Interfaces;
using BudgetApp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentRepository _paymentRepo;

    public PaymentsController(IPaymentRepository paymentRepo) => _paymentRepo = paymentRepo;

    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] ConfirmPaymentRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var payment = await _paymentRepo.GetByIdAsync(id, ct);
        if (payment is null) return NotFound();

        payment.MontoPagado = request.MontoPagado;
        payment.FechaPago = request.FechaPago;
        payment.Status = PaymentStatus.Pagado;

        await _paymentRepo.UpdateAsync(payment, ct);
        return NoContent();
    }

    [HttpDelete("{id}/confirm")]
    public async Task<IActionResult> Undo(Guid id, CancellationToken ct)
    {
        var payment = await _paymentRepo.GetByIdAsync(id, ct);
        if (payment is null) return NotFound();

        payment.MontoPagado = null;
        payment.FechaPago = null;
        payment.Status = PaymentStatus.Pendiente;

        await _paymentRepo.UpdateAsync(payment, ct);
        return NoContent();
    }
}
