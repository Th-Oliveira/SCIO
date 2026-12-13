using System.Globalization;
using SCIO.Application.Intelligence;

namespace SCIO.Infrastructure.Intelligence;

internal static class CompositorRecomendacao
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly string[] CriteriosConhecidos = ["preco", "prazo", "garantia"];

    public static string[] ObterFocos(DadosAnalise dados) => CriteriosConhecidos
        .Where(nome => dados.Criterios.Any(criterio =>
            criterio.Peso > 0 && string.Equals(criterio.Criterio, nome, StringComparison.OrdinalIgnoreCase)))
        .ToArray();

    public static string Montar(DadosAnalise dados, string foco)
    {
        var opcoes = dados.Opcoes.OrderBy(item => item.Posicao).ThenBy(item => item.Numero).ToArray();
        var fatos = CriarFatos(opcoes[0], opcoes[1]);
        var outros = fatos.Where(item => item.Key != foco).Select(item => item.Value);
        return $"{ResumirClassificacao(opcoes)} Critério destacado pela IA: {fatos[foco]}. " +
            $"Outros dados para decisão: {string.Join("; ", outros)}.";
    }

    private static string ResumirClassificacao(IReadOnlyList<OpcaoAnalise> opcoes)
    {
        var lideres = opcoes.Where(item => item.Posicao == 1).ToArray();
        if (lideres.Length > 1)
        {
            var numeros = string.Join(", ", lideres.Select(item => item.Numero));
            return $"Empate na primeira posição entre as opções {numeros}, com {Pontos(lideres[0].Pontuacao)} pontos.";
        }

        return $"A opção {opcoes[0].Numero} lidera com {Pontos(opcoes[0].Pontuacao)} pontos; " +
            $"a opção {opcoes[1].Numero} tem {Pontos(opcoes[1].Pontuacao)} pontos.";
    }

    private static Dictionary<string, string> CriarFatos(OpcaoAnalise primeira, OpcaoAnalise segunda) => new()
    {
        ["preco"] = $"Preço: opção {primeira.Numero} R$ {Pontos(primeira.Preco)} e opção {segunda.Numero} R$ {Pontos(segunda.Preco)}",
        ["prazo"] = $"Prazo: opção {primeira.Numero} {primeira.PrazoEntregaDias} dias e opção {segunda.Numero} {segunda.PrazoEntregaDias} dias",
        ["garantia"] = $"Garantia: opção {primeira.Numero} {primeira.GarantiaMeses} meses e opção {segunda.Numero} {segunda.GarantiaMeses} meses"
    };

    private static string Pontos(decimal valor) => valor.ToString("N2", Cultura);
}
