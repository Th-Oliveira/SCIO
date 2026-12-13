using SCIO.Domain.Entities;
using SCIO.Domain.ValueObjects;

using Xunit;

namespace SCIO.Tests.Domain;

public class OrcamentoTests
{
    [Fact]
    public void DeveCriarOrcamentoComDadosValidos()
    {
        var cotacaoId = Guid.NewGuid();
        var dados = CriarDadosValidos();

        var orcamento = new Orcamento(cotacaoId, dados);

        Assert.NotEqual(Guid.Empty, orcamento.Id);
        Assert.Equal(cotacaoId, orcamento.CotacaoId);
        Assert.Equal(dados.FornecedorId, orcamento.FornecedorId);
        Assert.Equal(dados.Preco, orcamento.Preco);
        Assert.Equal(dados.PrazoEntregaDias, orcamento.PrazoEntregaDias);
        Assert.Equal(dados.GarantiaMeses, orcamento.GarantiaMeses);
    }

    [Fact]
    public void DeveImpedirOrcamentoComPrecoZero()
    {
        var dados = CriarDadosValidos() with { Preco = 0 };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Orcamento(Guid.NewGuid(), dados));
    }

    [Fact]
    public void DeveImpedirOrcamentoComPrecoNegativo()
    {
        var dados = CriarDadosValidos() with { Preco = -100 };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Orcamento(Guid.NewGuid(), dados));
    }

    [Fact]
    public void DeveImpedirPrazoEntregaNegativo()
    {
        var dados = CriarDadosValidos() with
        {
            PrazoEntregaDias = -1
        };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Orcamento(Guid.NewGuid(), dados));
    }

    [Fact]
    public void DeveImpedirGarantiaNegativa()
    {
        var dados = CriarDadosValidos() with
        {
            GarantiaMeses = -1
        };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Orcamento(Guid.NewGuid(), dados));
    }

    [Fact]
    public void DevePermitirEntregaImediataESemGarantiaAdicional()
    {
        var dados = CriarDadosValidos() with
        {
            PrazoEntregaDias = 0,
            GarantiaMeses = 0
        };

        var orcamento = new Orcamento(Guid.NewGuid(), dados);

        Assert.Equal(0, orcamento.PrazoEntregaDias);
        Assert.Equal(0, orcamento.GarantiaMeses);
    }

    [Fact]
    public void DeveImpedirOrcamentoSemCotacao()
    {
        var dados = CriarDadosValidos();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Orcamento(Guid.Empty, dados));
    }

    [Fact]
    public void DeveImpedirOrcamentoSemFornecedor()
    {
        var dados = CriarDadosValidos() with
        {
            FornecedorId = Guid.Empty
        };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Orcamento(Guid.NewGuid(), dados));
    }

    private static DadosOrcamento CriarDadosValidos()
    {
        return new DadosOrcamento
        {
            FornecedorId = Guid.NewGuid(),
            Preco = 1500m,
            PrazoEntregaDias = 5,
            GarantiaMeses = 12
        };
    }
}