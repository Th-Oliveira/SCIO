using SCIO.Application.DTOs;
using SCIO.Application.Intelligence;

namespace SCIO.Application.Services;

public sealed class ServicoRecomendacao(
    ServicoComparacao comparacoes, IAnaliseOrcamentos analisador)
{
    public async Task<RespostaRecomendacao> RecomendarAsync(
        DadosComparacao dados, string solicitanteId)
    {
        var comparacao = await comparacoes.CompararAsync(dados, solicitanteId);
        var analise = await analisador.AnalisarAsync(DadosAnalise.Criar(comparacao));
        return new RespostaRecomendacao(comparacao, analise);
    }
}
