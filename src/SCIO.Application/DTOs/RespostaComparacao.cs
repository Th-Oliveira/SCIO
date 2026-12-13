using SCIO.Domain.ValueObjects;

namespace SCIO.Application.DTOs;

public sealed record RespostaComparacao(
    PerfilComparacao Perfil, IReadOnlyList<ResultadoOrcamento> Classificacao);
