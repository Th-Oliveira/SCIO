using SCIO.Domain.Entities;

namespace SCIO.Domain.Strategies;

public sealed class AvaliacaoPorPrazo : IEstrategiaAvaliacao
{
    public string Criterio => "prazo";

    public IReadOnlyDictionary<Guid, decimal> Avaliar(IReadOnlyList<Orcamento> orcamentos)
    {
        var menorPrazo = orcamentos.Min(orcamento => orcamento.PrazoEntregaDias);
        return orcamentos.ToDictionary(
            orcamento => orcamento.Id,
            orcamento => CalcularPontuacao(menorPrazo, orcamento.PrazoEntregaDias));
    }

    private static decimal CalcularPontuacao(int menorPrazo, int prazo)
    {
        if (menorPrazo == 0)
            return 100m / (prazo + 1m);

        return (decimal)menorPrazo / prazo * 100m;
    }
}
