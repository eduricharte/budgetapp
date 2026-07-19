using System.ComponentModel.DataAnnotations;

namespace BudgetApp.Application.DTOs;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public int Orden { get; set; }
    public decimal MontoObjetivo { get; set; }
}

public class CreateCategoryRequest
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Prioridad { get; set; }

    [Range(0, 1000)]
    public int Orden { get; set; }

    [Range(0, double.MaxValue)]
    public decimal MontoObjetivo { get; set; }
}
