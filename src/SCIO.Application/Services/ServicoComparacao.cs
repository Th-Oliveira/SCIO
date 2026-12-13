using SCIO.Application.DTOs;
using SCIO.Domain.Builders;
using SCIO.Domain.Strategies;
using SCIO.Domain.ValueObjects;

namespace SCIO.Application.Services;

public sealed class ServicoComparacao(ServicoOrcamento servicoOrcamento, ComparadorOrcamentos comparador)
{
    public async Task<RespostaComparacao> CompararAsync(DadosComparacao dados, string solicitanteId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(dados.CotacaoId, Guid.Empty);
        var orcamentos = await servicoOrcamento.ListarDoSolicitanteAsync(dados.CotacaoId, solicitanteId);
        var perfil = ConstruirPerfil(dados);
        return new RespostaComparacao(perfil, comparador.Comparar(orcamentos, perfil));
    }

    private static PerfilComparacao ConstruirPerfil(DadosComparacao dados)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dados.Perfil);
        var diretor = new DiretorPerfilComparacao(new ConstrutorPerfilComparacao());
        if (dados.Perfil.Trim().Equals("personalizado", StringComparison.OrdinalIgnoreCase))
            return diretor.ConstruirPersonalizado(dados.Criterios ?? []);

        if (dados.Criterios is { Count: > 0 })
            throw new ArgumentException("Não informe critérios personalizados para um perfil predefinido.");

        return diretor.ConstruirPredefinido(dados.Perfil);
    }
}
