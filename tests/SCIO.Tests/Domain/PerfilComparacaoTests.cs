using SCIO.Domain.Builders;
using SCIO.Domain.ValueObjects;
using Xunit;

namespace SCIO.Tests.Domain;

public sealed class PerfilComparacaoTests
{
    private readonly DiretorPerfilComparacao diretor = new(new ConstrutorPerfilComparacao());

    [Fact]
    public void DeveConstruirPerfilEquilibrado()
    {
        var perfil = diretor.ConstruirPredefinido("equilibrado");
        Assert.Equal("equilibrado", perfil.Nome);
        Assert.Equal(new decimal[] { 50, 30, 20 }, perfil.Criterios.Select(item => item.Peso));
    }

    [Fact]
    public void DeveConstruirPerfilPersonalizadoComPesosRelativos()
    {
        var perfil = diretor.ConstruirPersonalizado([new("preco", 2), new("prazo", 1)]);
        Assert.Equal(3m, perfil.Criterios.Sum(item => item.Peso));
    }

    [Fact]
    public void DeveRejeitarPesosZerados()
    {
        Assert.Throws<ArgumentException>(() => diretor.ConstruirPersonalizado([new("preco", 0)]));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void DeveRejeitarPesoForaDoIntervalo(int peso)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => diretor.ConstruirPersonalizado([new("preco", peso)]));
    }

    [Fact]
    public void DeveRejeitarCriterioRepetido()
    {
        Assert.Throws<ArgumentException>(() => diretor.ConstruirPersonalizado(
            [new("preco", 30), new(" PRECO ", 70)]));
    }

    [Fact]
    public void DevePreservarPerfilAnteriorAoConstruirOutro()
    {
        var anterior = diretor.ConstruirPredefinido("equilibrado");
        var novo = diretor.ConstruirPredefinido("economia");
        Assert.Equal(50m, anterior.Criterios[0].Peso);
        Assert.Equal(100m, novo.Criterios[0].Peso);
    }

    [Fact]
    public void DeveRejeitarPerfilDesconhecido()
    {
        Assert.Throws<ArgumentException>(() => diretor.ConstruirPredefinido("inexistente"));
    }
}
