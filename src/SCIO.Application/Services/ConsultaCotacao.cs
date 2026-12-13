using SCIO.Domain.Exceptions;
using SCIO.Domain.Repositories;

namespace SCIO.Application.Services;

internal static class ConsultaCotacao
{
    internal static async Task ExigirProprietarioAsync(this IRepositorioCotacao cotacoes, DadosAcessoCotacao dados)
    {
        var cotacao = await cotacoes.BuscarAsync(dados.CotacaoId);
        if (cotacao is null || cotacao.SolicitanteId != dados.SolicitanteId)
            throw new RecursoNaoEncontradoException("Cotação não encontrada.");
    }
}
