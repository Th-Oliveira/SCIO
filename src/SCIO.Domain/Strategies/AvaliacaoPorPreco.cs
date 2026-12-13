using SCIO.Domain.Entities;

namespace SCIO.Domain.Strategies;

public sealed class AvaliacaoPorPreco : IEstrategiaAvaliacao
{
    public string Criterio => "preco";

    public IReadOnlyDictionary<Guid, decimal> Avaliar(IReadOnlyList<Orcamento> orcamentos)
    {
        var menorPreco = orcamentos.Min(orcamento => orcamento.Preco);
        return orcamentos.ToDictionary(
            orcamento => orcamento.Id,
            orcamento => menorPreco / orcamento.Preco * 100m);
    }
}
