using System.Net;
using System.Text;
using System.Text.Json;
using SCIO.Application.DTOs;
using SCIO.Application.Intelligence;
using SCIO.Domain.Builders;
using SCIO.Domain.Entities;
using SCIO.Domain.ValueObjects;
using SCIO.Infrastructure.Intelligence;
using Xunit;

namespace SCIO.Tests.Application;

public sealed class RecomendacaoTests
{
    [Fact]
    public void DevePrepararSomenteDadosNecessarios()
    {
        var orcamento = CriarOrcamento();
        var perfil = new DiretorPerfilComparacao(new ConstrutorPerfilComparacao())
            .ConstruirPredefinido("economia");
        var comparacao = new RespostaComparacao(perfil,
            [new ResultadoOrcamento { Orcamento = orcamento, Posicao = 1, Pontuacao = 100 }]);
        var dados = DadosAnalise.Criar(comparacao);
        Assert.Equal(100m, Assert.Single(dados.Opcoes).Pontuacao);
        var json = JsonSerializer.Serialize(dados);
        Assert.DoesNotContain(orcamento.Id.ToString(), json);
        Assert.DoesNotContain(orcamento.CotacaoId.ToString(), json);
        Assert.DoesNotContain(orcamento.FornecedorId.ToString(), json);
    }

    [Fact]
    public async Task DeveInterpretarRespostaDoModelo()
    {
        using var manipulador = CriarRespostaModelo("""{"foco":"prazo"}""");
        using var cliente = CriarCliente(manipulador);
        var resultado = await CriarAdaptador(cliente).AnalisarAsync(CriarDados());
        Assert.True(resultado.Disponivel);
        Assert.Contains("A opção 1 lidera com 96,05 pontos; a opção 2 tem 69,00 pontos.", resultado.Texto);
        Assert.Contains("Critério destacado pela IA: Prazo: opção 1 3 dias e opção 2 10 dias", resultado.Texto);
        Assert.Contains("R$ 3.800,00", resultado.Texto);
        Assert.DoesNotContain("Empate", resultado.Texto);
        Assert.Equal("/api/generate", manipulador.Caminho);
        using var json = JsonDocument.Parse(manipulador.Corpo!);
        Assert.Equal("qwen2.5:3b", json.RootElement.GetProperty("model").GetString());
        Assert.False(json.RootElement.GetProperty("stream").GetBoolean());
        var permitidos = json.RootElement.GetProperty("format").GetProperty("properties")
            .GetProperty("foco").GetProperty("enum");
        Assert.Equal(3, permitidos.GetArrayLength());
    }

    [Fact]
    public async Task DeveExplicarEconomiaComPontuacoesReais()
    {
        using var cliente = CriarCliente(CriarRespostaModelo("""{"foco":"preco"}"""));
        var resultado = await CriarAdaptador(cliente).AnalisarAsync(CriarDadosEconomia());
        Assert.True(resultado.Disponivel);
        Assert.Contains("A opção 1 lidera com 100,00 pontos; a opção 2 tem 92,11 pontos.", resultado.Texto);
        Assert.Contains("Preço: opção 1 R$ 3.500,00 e opção 2 R$ 3.800,00", resultado.Texto);
        Assert.DoesNotContain("Empate", resultado.Texto);
    }

    [Fact]
    public async Task DeveRejeitarFocoSemPesoPositivo()
    {
        using var cliente = CriarCliente(CriarRespostaModelo("""{"foco":"garantia"}"""));
        var resultado = await CriarAdaptador(cliente).AnalisarAsync(CriarDadosEconomia());
        Assert.False(resultado.Disponivel);
    }

    [Fact]
    public async Task DeveReconhecerSomenteEmpateReal()
    {
        var dados = CriarDados();
        var segunda = dados.Opcoes[1] with { Posicao = 1, Pontuacao = dados.Opcoes[0].Pontuacao };
        dados = dados with { Opcoes = [dados.Opcoes[0], segunda] };
        using var cliente = CriarCliente(CriarRespostaModelo("""{"foco":"preco"}"""));
        var resultado = await CriarAdaptador(cliente).AnalisarAsync(dados);
        Assert.True(resultado.Disponivel);
        Assert.Contains("Empate na primeira posição entre as opções 1, 2", resultado.Texto);
        Assert.DoesNotContain("lidera", resultado.Texto);
    }

    [Fact]
    public async Task DeveRejeitarTextoLivreDoModelo()
    {
        using var cliente = CriarCliente(CriarRespostaModelo("A opção mais cara é a mais barata."));
        var resultado = await CriarAdaptador(cliente).AnalisarAsync(CriarDados());
        Assert.False(resultado.Disponivel);
    }

    [Fact]
    public async Task DeveTratarFalhaHttp()
    {
        using var cliente = CriarCliente(new ManipuladorTeste(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        var resultado = await CriarAdaptador(cliente).AnalisarAsync(CriarDados());
        Assert.False(resultado.Disponivel);
    }

    [Theory]
    [InlineData("{}")] 
    [InlineData("{\"done\":true,\"response\":\" \"}")]
    [InlineData("nao-json")]
    public async Task DeveTratarRespostaInvalida(string corpo)
    {
        using var cliente = CriarCliente(new ManipuladorTeste(new HttpResponseMessage(HttpStatusCode.OK)
        { Content = new StringContent(corpo) }));
        var resultado = await CriarAdaptador(cliente).AnalisarAsync(CriarDados());
        Assert.False(resultado.Disponivel);
    }

    private static Orcamento CriarOrcamento() => new(Guid.NewGuid(), new DadosOrcamento
    { FornecedorId = Guid.NewGuid(), Preco = 3500, PrazoEntregaDias = 5, GarantiaMeses = 12 });

    private static DadosAnalise CriarDados() => new([new("preco", 50), new("prazo", 30), new("garantia", 20)],
        [new OpcaoAnalise { Numero = 1, Posicao = 1, Preco = 3800, PrazoEntregaDias = 3, GarantiaMeses = 12, Pontuacao = 96.05m },
         new OpcaoAnalise { Numero = 2, Posicao = 2, Preco = 3500, PrazoEntregaDias = 10, GarantiaMeses = 6, Pontuacao = 69m }]);

    private static DadosAnalise CriarDadosEconomia()
    {
        var dados = CriarDados();
        return new DadosAnalise([new("preco", 100), new("prazo", 0), new("garantia", 0)],
            [dados.Opcoes[1] with { Numero = 1, Posicao = 1, Pontuacao = 100m },
             dados.Opcoes[0] with { Numero = 2, Posicao = 2, Pontuacao = 92.11m }]);
    }

    private static ManipuladorTeste CriarRespostaModelo(string texto) => new(new HttpResponseMessage(HttpStatusCode.OK)
    { Content = new StringContent(JsonSerializer.Serialize(new { done = true, response = texto }), Encoding.UTF8, "application/json") });

    private static HttpClient CriarCliente(HttpMessageHandler manipulador) => new(manipulador)
    { BaseAddress = new Uri("http://localhost:11434/") };

    private static AdaptadorOllama CriarAdaptador(HttpClient cliente) => new(cliente, new OpcoesOllama("qwen2.5:3b"));

    private sealed class ManipuladorTeste(HttpResponseMessage resposta) : HttpMessageHandler
    {
        public string? Corpo { get; private set; }
        public string? Caminho { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage requisicao, CancellationToken cancelamento)
        {
            Caminho = requisicao.RequestUri?.AbsolutePath;
            Corpo = await requisicao.Content!.ReadAsStringAsync(cancelamento);
            return resposta;
        }
    }
}
