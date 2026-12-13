using SCIO.Domain.Entities;
using SCIO.Domain.Exceptions;
using SCIO.Domain.ValueObjects;

namespace SCIO.Domain.Strategies;

public sealed class ComparadorOrcamentos(IEnumerable<IEstrategiaAvaliacao> estrategias)
{
    private readonly IReadOnlyDictionary<string, IEstrategiaAvaliacao> estrategiasPorCriterio =
        estrategias.ToDictionary(estrategia => estrategia.Criterio, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<ResultadoOrcamento> Comparar(
        IReadOnlyList<Orcamento> orcamentos, PerfilComparacao perfil)
    {
        ArgumentNullException.ThrowIfNull(perfil);
        ValidarOrcamentos(orcamentos);
        var pontuacoes = perfil.Criterios
            .Select(criterio => AvaliarCriterio(criterio, orcamentos)).ToArray();

        var resultados = orcamentos.Select(orcamento => new ResultadoOrcamento
        {
            Orcamento = orcamento,
            Pontuacao = CalcularPontuacao(orcamento.Id, pontuacoes),
            Posicao = 0
        });

        return Classificar(resultados);
    }

    private static void ValidarOrcamentos(IReadOnlyList<Orcamento> orcamentos)
    {
        ArgumentNullException.ThrowIfNull(orcamentos);
        if (orcamentos.Count < 2)
            throw new ConflitoDeNegocioException("São necessários pelo menos dois orçamentos.");

        if (orcamentos.Select(orcamento => orcamento.CotacaoId).Distinct().Count() != 1)
            throw new ArgumentException("Os orçamentos devem pertencer à mesma cotação.");

        if (orcamentos.Select(orcamento => orcamento.Id).Distinct().Count() != orcamentos.Count)
            throw new ArgumentException("Não é permitido repetir um orçamento na comparação.");
    }

    private PontuacaoCriterio AvaliarCriterio(PesoCriterio criterio, IReadOnlyList<Orcamento> orcamentos)
    {
        if (!estrategiasPorCriterio.TryGetValue(criterio.Criterio, out var estrategia))
            throw new ArgumentException($"Critério desconhecido: {criterio.Criterio}.");

        return new PontuacaoCriterio(criterio.Peso, estrategia.Avaliar(orcamentos));
    }

    private static decimal CalcularPontuacao(Guid orcamentoId, IReadOnlyList<PontuacaoCriterio> pontuacoes)
    {
        var totalPesos = pontuacoes.Sum(criterio => criterio.Peso);
        var soma = pontuacoes.Sum(criterio => criterio.Pontuacoes[orcamentoId] * criterio.Peso);
        return decimal.Round(soma / totalPesos, 2, MidpointRounding.AwayFromZero);
    }

    private static IReadOnlyList<ResultadoOrcamento> Classificar(IEnumerable<ResultadoOrcamento> resultados)
    {
        var ordenados = resultados.OrderByDescending(item => item.Pontuacao)
            .ThenBy(item => item.Orcamento.Id).ToArray();
        var posicoes = ordenados.Select(item => item.Pontuacao).Distinct()
            .Select((pontuacao, indice) => (pontuacao, posicao: indice + 1))
            .ToDictionary(item => item.pontuacao, item => item.posicao);

        return ordenados.Select(item => item with { Posicao = posicoes[item.Pontuacao] }).ToArray();
    }
}
