using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Application.DTOs;

public class CalculateAllocationRequest
{
    [Required]
    public Guid IncomeId { get; set; }
}
