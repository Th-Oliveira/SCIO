using SCIO.Domain.ValueObjects;

namespace SCIO.Application.DTOs;

public sealed record DadosComparacao
{
    public Guid CotacaoId { get; init; }
    public string Perfil { get; init; } = "personalizado";
    public IReadOnlyList<PesoCriterio>? Criterios { get; init; }
}
