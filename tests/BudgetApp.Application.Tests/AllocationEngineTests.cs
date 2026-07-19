using BudgetApp.Application.Common;
using BudgetApp.Application.Services;
using Xunit;

namespace BudgetApp.Application.Tests;

public class AllocationEngineTests
{
    private readonly AllocationEngine _engine = new();

    [Fact]
    public void Calculate_ReparteEnOrdenDePrioridad()
    {
        var items = new List<PriorityItem>
        {
            new(Guid.NewGuid(), Prioridad: 2, MontoObjetivo: 1000, EsDeuda: false),
            new(Guid.NewGuid(), Prioridad: 1, MontoObjetivo: 500, EsDeuda: false)
        };

        var resultado = _engine.Calculate(1200, items);

        Assert.Equal(500, resultado.Planes[0].MontoPlaneado); // prioridad 1 se asigna completo
        Assert.Equal(700, resultado.Planes[1].MontoPlaneado); // prioridad 2 solo recibe lo que queda
        Assert.Equal(0, resultado.Sobrante);
    }

    [Fact]
    public void Calculate_NuncaAsignaMasDeLoDisponible()
    {
        var items = new List<PriorityItem>
        {
            new(Guid.NewGuid(), 1, 5000, false)
        };

        var resultado = _engine.Calculate(1000, items);

        Assert.Equal(1000, resultado.Planes[0].MontoPlaneado);
        Assert.Equal(0, resultado.Sobrante);
    }

    [Fact]
    public void Calculate_CalculaSobranteCorrectamente()
    {
        var items = new List<PriorityItem>
        {
            new(Guid.NewGuid(), 1, 300, false)
        };

        var resultado = _engine.Calculate(1000, items);

        Assert.Equal(700, resultado.Sobrante);
    }

    [Fact]
    public void Calculate_IngresoNegativoOCero_LanzaExcepcion()
    {
        var items = new List<PriorityItem> { new(Guid.NewGuid(), 1, 100, false) };

        Assert.Throws<ArgumentException>(() => _engine.Calculate(0, items));
        Assert.Throws<ArgumentException>(() => _engine.Calculate(-100, items));
    }
}
