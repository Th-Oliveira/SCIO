namespace SCIO.Domain.Strategies;

internal sealed record PontuacaoCriterio(decimal Peso, IReadOnlyDictionary<Guid, decimal> Pontuacoes);
