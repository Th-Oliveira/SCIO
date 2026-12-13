using SCIO.Domain.Entities;

namespace SCIO.Domain.Strategies;

public sealed class AvaliacaoPorGarantia : IEstrategiaAvaliacao
{
    public string Criterio => "garantia";

    public IReadOnlyDictionary<Guid, decimal> Avaliar(IReadOnlyList<Orcamento> orcamentos)
    {
        var maiorGarantia = orcamentos.Max(orcamento => orcamento.GarantiaMeses);
        return orcamentos.ToDictionary(
            orcamento => orcamento.Id,
            orcamento => CalcularPontuacao(maiorGarantia, orcamento.GarantiaMeses));
    }

    private static decimal CalcularPontuacao(int maiorGarantia, int garantia)
    {
        if (maiorGarantia == 0)
            return 100m;

        return (decimal)garantia / maiorGarantia * 100m;
    }
}
