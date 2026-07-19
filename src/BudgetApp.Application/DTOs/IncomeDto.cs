using System.ComponentModel.DataAnnotations;
using BudgetApp.Domain.Enums;

namespace BudgetApp.Application.DTOs;

public class IncomeDto
{
    public Guid Id { get; set; }
    public decimal Monto { get; set; }
    public DateOnly Fecha { get; set; }
    public IncomeType Tipo { get; set; }
}

public class CreateIncomeRequest
{
    [Range(0.01, double.MaxValue)]
    public decimal Monto { get; set; }

    [Required]
    public DateOnly Fecha { get; set; }

    [Required]
    public IncomeType Tipo { get; set; }
}
