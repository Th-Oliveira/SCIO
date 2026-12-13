using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SCIO.Application.DTOs;
using SCIO.Application.Intelligence;
using SCIO.Application.Notifications;
using SCIO.Application.Services;
using SCIO.Domain.Entities;
using SCIO.Domain.Exceptions;
using SCIO.Domain.Strategies;
using SCIO.Infrastructure.Data;
using SCIO.Infrastructure.Repositories;

namespace SCIO.Tests.Application;

public sealed class ServicosComPersistenciaTests : IDisposable
{
    private const string Solicitante = "solicitante-teste";
    private const string Fornecedor = "fornecedor-teste";
    private const string OutroUsuario = "outro-teste";
    private readonly SqliteConnection conexao;
    private readonly ContextoBancoDados contexto;
    private readonly ServicoCotacao cotacoes;
    private readonly ServicoFornecedor fornecedores;
    private readonly ServicoOrcamento orcamentos;
    private readonly ServicoComparacao comparacoes;

    public ServicosComPersistenciaTests()
    {
        conexao = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        conexao.Open();
        var opcoes = new DbContextOptionsBuilder<ContextoBancoDados>()
            .UseSqlite(conexao).Options;
        contexto = new ContextoBancoDados(opcoes);
        contexto.Database.EnsureCreated();
        var repositorioCotacao = new RepositorioCotacao(contexto);
        var repositorioFornecedor = new RepositorioFornecedor(contexto);
        cotacoes = new ServicoCotacao(repositorioCotacao, repositorioFornecedor);
        fornecedores = new ServicoFornecedor(repositorioFornecedor);
        orcamentos = new ServicoOrcamento(new RepositorioOrcamento(contexto), repositorioCotacao);
        comparacoes = new ServicoComparacao(orcamentos, new ComparadorOrcamentos(
            [new AvaliacaoPorPreco(), new AvaliacaoPorPrazo(), new AvaliacaoPorGarantia()]));
    }

    [Fact]
    public async Task DeveCadastrarEConsultarCotacaoEFornecedor()
    {
        var dados = await PrepararCotacaoAsync();
        var cotacao = Assert.Single(await cotacoes.ListarDoSolicitanteAsync(Solicitante));
        Assert.Equal(dados.CotacaoId, cotacao.Id);
        Assert.Equal(dados.FornecedorId, Assert.Single(await fornecedores.ListarAsync()).Id);
        Assert.Equal(cotacao.Id, Assert.Single(await cotacoes.ListarDoFornecedorAsync(Fornecedor)).Id);
        Assert.Empty(await cotacoes.ListarDoFornecedorAsync(OutroUsuario));
    }

    [Fact]
    public async Task DeveRejeitarVinculoDuplicado()
    {
        var dados = await PrepararCotacaoAsync();
        var vinculo = new DadosVinculoFornecedor(dados.CotacaoId, dados.FornecedorId);
        await Assert.ThrowsAsync<ConflitoDeNegocioException>(() => cotacoes.VincularFornecedorAsync(vinculo, Solicitante));
        Assert.Equal(1, await contexto.CotacoesFornecedores.CountAsync());
    }

    [Fact]
    public async Task DeveRejeitarVinculoComFornecedorInexistente()
    {
        var dados = await PrepararCotacaoAsync();
        var vinculo = new DadosVinculoFornecedor(dados.CotacaoId, Guid.NewGuid());
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => cotacoes.VincularFornecedorAsync(vinculo, Solicitante));
    }

    [Fact]
    public async Task DeveImpedirAcessoACotacaoDeOutroSolicitante()
    {
        var dados = await PrepararCotacaoAsync();
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => orcamentos.CadastrarManualAsync(dados, OutroUsuario));
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => orcamentos.ListarDoSolicitanteAsync(dados.CotacaoId, OutroUsuario));
        Assert.Empty(await contexto.Orcamentos.ToListAsync());
    }

    [Fact]
    public async Task DeveRejeitarOrcamentoInvalidoSemPersistir()
    {
        var dados = await PrepararCotacaoAsync();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => orcamentos.CadastrarManualAsync(dados with { Preco = -1 }, Solicitante));
        Assert.Empty(await contexto.Orcamentos.ToListAsync());
    }

    [Fact]
    public async Task DevePublicarEventoSomenteAposPersistirEnvio()
    {
        var dados = await PrepararCotacaoAsync();
        var publicador = new PublicadorTeste(contexto);
        var envio = new ServicoEnvioOrcamento(orcamentos, publicador);
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => envio.EnviarAsync(dados, OutroUsuario));
        Assert.Empty(publicador.Eventos);
        await orcamentos.CadastrarManualAsync(dados, Solicitante);
        Assert.Empty(publicador.Eventos);
        var recebido = await envio.EnviarAsync(dados with { Preco = 3800 }, Fornecedor);
        var evento = Assert.Single(publicador.Eventos);
        Assert.Equal(recebido.Id, evento.Orcamento.Id);
        Assert.Equal(Solicitante, evento.SolicitanteId);
        Assert.Equal(2, await contexto.Orcamentos.CountAsync());
    }

    [Fact]
    public async Task DeveConsultarSomenteOrcamentosDoProprioFornecedor()
    {
        var dados = await PrepararCotacaoAsync();
        var outro = await fornecedores.CadastrarAsync("Outra loja", OutroUsuario);
        await cotacoes.VincularFornecedorAsync(new DadosVinculoFornecedor(dados.CotacaoId, outro.Id), Solicitante);
        await orcamentos.CadastrarManualAsync(dados, Solicitante);
        await orcamentos.CadastrarManualAsync(dados with { FornecedorId = outro.Id }, Solicitante);
        var proprio = Assert.Single(await orcamentos.ListarDoFornecedorAsync(dados.CotacaoId, Fornecedor));
        Assert.Equal(dados.FornecedorId, proprio.FornecedorId);
    }

    [Fact]
    public async Task DeveCompararOrcamentosPersistidosConformePerfil()
    {
        var dados = await PrepararComparacaoAsync();
        var equilibrado = await comparacoes.CompararAsync(dados, Solicitante);
        var economia = await comparacoes.CompararAsync(dados with { Perfil = "economia" }, Solicitante);
        Assert.Equal(3800m, equilibrado.Classificacao[0].Orcamento.Preco);
        Assert.Equal(96.05m, equilibrado.Classificacao[0].Pontuacao);
        Assert.Equal(3500m, economia.Classificacao[0].Orcamento.Preco);
        Assert.Equal(100m, economia.Classificacao[0].Pontuacao);
    }

    [Fact]
    public async Task DevePreservarClassificacaoQuandoIaIndisponivel()
    {
        var dados = await PrepararComparacaoAsync();
        var servico = new ServicoRecomendacao(comparacoes, new AnaliseIndisponivel());
        var resposta = await servico.RecomendarAsync(dados, Solicitante);
        Assert.False(resposta.Analise.Disponivel);
        Assert.Equal(96.05m, resposta.Comparacao.Classificacao[0].Pontuacao);
        Assert.Equal(2, resposta.Comparacao.Classificacao.Count);
    }

    private async Task<DadosCadastroOrcamento> PrepararCotacaoAsync()
    {
        var cotacao = await cotacoes.CadastrarAsync(Solicitante, "Compra de teste");
        var fornecedor = await fornecedores.CadastrarAsync("Loja de teste", Fornecedor);
        await cotacoes.VincularFornecedorAsync(new DadosVinculoFornecedor(cotacao.Id, fornecedor.Id), Solicitante);
        return new DadosCadastroOrcamento
        {
            CotacaoId = cotacao.Id,
            FornecedorId = fornecedor.Id,
            Preco = 3500,
            PrazoEntregaDias = 10,
            GarantiaMeses = 6
        };
    }

    private async Task<DadosComparacao> PrepararComparacaoAsync()
    {
        var dados = await PrepararCotacaoAsync();
        var outro = await fornecedores.CadastrarAsync("Outra loja");
        await cotacoes.VincularFornecedorAsync(new DadosVinculoFornecedor(dados.CotacaoId, outro.Id), Solicitante);
        await orcamentos.CadastrarManualAsync(dados, Solicitante);
        await orcamentos.CadastrarManualAsync(dados with
        {
            FornecedorId = outro.Id,
            Preco = 3800,
            PrazoEntregaDias = 3,
            GarantiaMeses = 12
        }, Solicitante);
        return new DadosComparacao { CotacaoId = dados.CotacaoId, Perfil = "equilibrado" };
    }

    public void Dispose()
    {
        contexto.Dispose();
        conexao.Dispose();
    }

    private sealed class PublicadorTeste(ContextoBancoDados contexto) : IPublicadorOrcamentoRecebido
    {
        public List<OrcamentoRecebido> Eventos { get; } = [];

        public async Task PublicarAsync(OrcamentoRecebido evento)
        {
            Assert.True(await contexto.Orcamentos.AsNoTracking().AnyAsync(item => item.Id == evento.Orcamento.Id));
            Eventos.Add(evento);
        }
    }

    private sealed class AnaliseIndisponivel : IAnaliseOrcamentos
    {
        public Task<ResultadoAnalise> AnalisarAsync(DadosAnalise dados)
        {
            return Task.FromResult(ResultadoAnalise.Indisponivel());
        }
    }
}
