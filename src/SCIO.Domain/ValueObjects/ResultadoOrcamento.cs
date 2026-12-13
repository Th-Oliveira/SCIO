using SCIO.Domain.Entities;

namespace SCIO.Domain.ValueObjects;

public sealed record ResultadoOrcamento
{
    public required Orcamento Orcamento { get; init; }
    public required decimal Pontuacao { get; init; }
    public required int Posicao { get; init; }
}
