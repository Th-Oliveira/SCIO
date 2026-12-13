using System.Net.Http.Json;
using System.Text.Json;
using SCIO.Application.Intelligence;

namespace SCIO.Infrastructure.Intelligence;

public sealed class AdaptadorOllama(HttpClient cliente, OpcoesOllama opcoes)
    : IAnaliseOrcamentos
{
    public async Task<ResultadoAnalise> AnalisarAsync(DadosAnalise dados)
    {
        var focos = CompositorRecomendacao.ObterFocos(dados);
        if (focos.Length == 0 || dados.Opcoes.Count < 2)
            return ResultadoAnalise.Indisponivel();

        try
        {
            using var resposta = await cliente.PostAsJsonAsync("api/generate", CriarRequisicao(dados, focos));
            resposta.EnsureSuccessStatusCode();
            var foco = await InterpretarAsync(resposta);
            if (foco is null || !focos.Contains(foco, StringComparer.Ordinal))
                return ResultadoAnalise.Indisponivel();

            return new ResultadoAnalise(true, CompositorRecomendacao.Montar(dados, foco));
        }
        catch (HttpRequestException)
        {
            return ResultadoAnalise.Indisponivel();
        }
        catch (OperationCanceledException)
        {
            return ResultadoAnalise.Indisponivel();
        }
        catch (JsonException)
        {
            return ResultadoAnalise.Indisponivel();
        }
    }

    private object CriarRequisicao(DadosAnalise dados, string[] focos) => new
    {
        model = opcoes.Modelo,
        system = """
            Escolha o critério que merece mais destaque na recomendação de orçamento.
            Considere os pesos do perfil e as diferenças entre as opções classificadas.
            Escolha apenas um dos FocosPermitidos e devolva somente o JSON {"foco":"..."}.
            Não gere explicações, números ou classificações: o sistema já possui esses dados.
            """,
        prompt = JsonSerializer.Serialize(new { Dados = dados, FocosPermitidos = focos }),
        format = new
        {
            type = "object",
            properties = new { foco = new { type = "string", @enum = focos } },
            required = new[] { "foco" },
            additionalProperties = false
        },
        stream = false,
        options = new { temperature = 0, num_predict = 64, num_ctx = 4096 }
    };

    private static async Task<string?> InterpretarAsync(HttpResponseMessage resposta)
    {
        using var documento = await JsonDocument.ParseAsync(await resposta.Content.ReadAsStreamAsync());
        var raiz = documento.RootElement;
        if (raiz.ValueKind != JsonValueKind.Object ||
            !raiz.TryGetProperty("done", out var concluido) || concluido.ValueKind != JsonValueKind.True ||
            !raiz.TryGetProperty("response", out var texto) || texto.ValueKind != JsonValueKind.String)
            return null;

        return ExtrairFoco(texto.GetString());
    }

    private static string? ExtrairFoco(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        using var documento = JsonDocument.Parse(texto);
        var raiz = documento.RootElement;
        if (raiz.ValueKind != JsonValueKind.Object || raiz.EnumerateObject().Count() != 1 ||
            !raiz.TryGetProperty("foco", out var foco) || foco.ValueKind != JsonValueKind.String)
            return null;

        return foco.GetString();
    }
}
