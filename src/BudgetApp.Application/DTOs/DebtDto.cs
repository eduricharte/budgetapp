using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Application.DTOs;

public class DebtDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal SaldoTotal { get; set; }
    public decimal PagoMensual { get; set; }
    public int Prioridad { get; set; }
    public int Orden { get; set; }
}

public class CreateDebtRequest
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal SaldoTotal { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PagoMensual { get; set; }

    [Range(1, 100)]
    public int Prioridad { get; set; }

    [Range(0, 1000)]
    public int Orden { get; set; }
}
