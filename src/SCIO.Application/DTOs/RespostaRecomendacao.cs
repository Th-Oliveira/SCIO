using SCIO.Application.Intelligence;

namespace SCIO.Application.DTOs;

public sealed record RespostaRecomendacao(
    RespostaComparacao Comparacao, ResultadoAnalise Analise);
