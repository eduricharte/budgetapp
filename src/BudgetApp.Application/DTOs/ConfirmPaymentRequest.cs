using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Application.DTOs;

public class ConfirmPaymentRequest
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "El monto pagado debe ser mayor a cero")]
    public decimal MontoPagado { get; set; }

    [Required]
    public DateOnly FechaPago { get; set; }
}
