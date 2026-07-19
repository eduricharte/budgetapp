namespace BudgetApp.Domain.Entities;

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; }
    public int Orden { get; set; }
    public decimal MontoObjetivo { get; set; }
    public bool Activa { get; set; } = true;
}
