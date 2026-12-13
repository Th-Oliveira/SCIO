using SCIO.Domain.Entities;

namespace SCIO.Domain.Strategies;

public interface IEstrategiaAvaliacao
{
    string Criterio { get; }
    IReadOnlyDictionary<Guid, decimal> Avaliar(IReadOnlyList<Orcamento> orcamentos);
}
