namespace BudgetApp.Application.DTOs;

public class BalanceDto
{
    public decimal DisponibleReal { get; set; }
    public decimal ComprometidoPendiente { get; set; }
    public decimal LibreDeVerdad => DisponibleReal - ComprometidoPendiente;
}
