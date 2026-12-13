using SCIO.Domain.Builders;
using SCIO.Domain.Entities;
using SCIO.Domain.Exceptions;
using SCIO.Domain.Strategies;
using SCIO.Domain.ValueObjects;
using Xunit;

namespace SCIO.Tests.Domain;

public sealed class ComparadorOrcamentosTests
{
    private readonly ComparadorOrcamentos comparador = new(
        [new AvaliacaoPorPreco(), new AvaliacaoPorPrazo(), new AvaliacaoPorGarantia()]);
    private readonly DiretorPerfilComparacao diretor = new(new ConstrutorPerfilComparacao());
    private readonly Guid cotacaoId = Guid.NewGuid();

    [Theory]
    [InlineData("economia", 3500)]
    [InlineData("rapidez", 3800)]
    [InlineData("garantia", 3800)]
    public void DeveAlterarClassificacaoConformePerfil(string perfil, int precoEsperado)
    {
        var resultados = comparador.Comparar(CriarOrcamentos(), diretor.ConstruirPredefinido(perfil));
        Assert.Equal((decimal)precoEsperado, resultados[0].Orcamento.Preco);
        Assert.Equal(100m, resultados[0].Pontuacao);
    }

    [Fact]
    public void DeveCalcularPontuacoesPonderadas()
    {
        var resultados = comparador.Comparar(CriarOrcamentos(), diretor.ConstruirPredefinido("equilibrado"));
        Assert.Equal(96.05m, resultados[0].Pontuacao);
        Assert.Equal(69m, resultados[1].Pontuacao);
        Assert.Equal(1, resultados[0].Posicao);
        Assert.Equal(2, resultados[1].Posicao);
    }

    [Fact]
    public void DeveNormalizarPesosRelativos()
    {
        var perfil = diretor.ConstruirPersonalizado([new("preco", 5), new("prazo", 3), new("garantia", 2)]);
        var resultados = comparador.Comparar(CriarOrcamentos(), perfil);
        Assert.Equal(96.05m, resultados[0].Pontuacao);
    }

    [Fact]
    public void DeveTratarEntregaImediata()
    {
        var dados = CriarOrcamentos();
        var imediato = CriarOrcamento(new DadosOrcamento
        {
            FornecedorId = Guid.NewGuid(), Preco = 4000m, PrazoEntregaDias = 0, GarantiaMeses = 0
        });
        var resultados = comparador.Comparar([dados[0], imediato], diretor.ConstruirPredefinido("rapidez"));
        Assert.Equal(imediato.Id, resultados[0].Orcamento.Id);
        Assert.Equal(100m, resultados[0].Pontuacao);
        Assert.Equal(9.09m, resultados[1].Pontuacao);
    }

    [Fact]
    public void DeveEmpatarQuandoNenhumPossuiGarantia()
    {
        var dados = new DadosOrcamento
        {
            FornecedorId = Guid.NewGuid(), Preco = 100m, PrazoEntregaDias = 1, GarantiaMeses = 0
        };
        var resultados = comparador.Comparar([CriarOrcamento(dados), CriarOrcamento(dados)],
            diretor.ConstruirPredefinido("garantia"));
        Assert.All(resultados, item => Assert.Equal(1, item.Posicao));
        Assert.All(resultados, item => Assert.Equal(100m, item.Pontuacao));
    }

    [Fact]
    public void DeveRejeitarMenosDeDoisOrcamentos()
    {
        var perfil = diretor.ConstruirPredefinido("equilibrado");
        Assert.Throws<ConflitoDeNegocioException>(() => comparador.Comparar([], perfil));
    }

    [Fact]
    public void DeveRejeitarOrcamentosDeCotacoesDiferentes()
    {
        var primeiro = CriarOrcamentos()[0];
        var segundo = new Orcamento(Guid.NewGuid(), new DadosOrcamento
        {
            FornecedorId = Guid.NewGuid(), Preco = 100m, PrazoEntregaDias = 1, GarantiaMeses = 0
        });
        var perfil = diretor.ConstruirPredefinido("equilibrado");
        Assert.Throws<ArgumentException>(() => comparador.Comparar([primeiro, segundo], perfil));
    }

    [Fact]
    public void DeveRejeitarCriterioDesconhecido()
    {
        var perfil = diretor.ConstruirPersonalizado([new("avaliacao", 100)]);
        Assert.Throws<ArgumentException>(() => comparador.Comparar(CriarOrcamentos(), perfil));
    }

    [Fact]
    public void DeveAceitarNovaEstrategiaSemAlterarComparador()
    {
        var extensivel = new ComparadorOrcamentos([new AvaliacaoPorPreco(), new AvaliacaoTeste()]);
        var perfil = diretor.ConstruirPersonalizado([new("teste", 100)]);
        var resultados = extensivel.Comparar(CriarOrcamentos(), perfil);
        Assert.All(resultados, item => Assert.Equal(42m, item.Pontuacao));
    }

    private Orcamento[] CriarOrcamentos()
    {
        return
        [
            CriarOrcamento(new DadosOrcamento { FornecedorId = Guid.NewGuid(), Preco = 3500m, PrazoEntregaDias = 10, GarantiaMeses = 6 }),
            CriarOrcamento(new DadosOrcamento { FornecedorId = Guid.NewGuid(), Preco = 3800m, PrazoEntregaDias = 3, GarantiaMeses = 12 })
        ];
    }

    private Orcamento CriarOrcamento(DadosOrcamento dados) => new(cotacaoId, dados);

    private sealed class AvaliacaoTeste : IEstrategiaAvaliacao
    {
        public string Criterio => "teste";
        public IReadOnlyDictionary<Guid, decimal> Avaliar(IReadOnlyList<Orcamento> orcamentos)
            => orcamentos.ToDictionary(orcamento => orcamento.Id, _ => 42m);
    }
}
