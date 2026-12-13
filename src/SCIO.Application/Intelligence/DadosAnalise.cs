using SCIO.Application.DTOs;
using SCIO.Domain.ValueObjects;

namespace SCIO.Application.Intelligence;

public sealed record DadosAnalise(
    IReadOnlyList<PesoCriterio> Criterios, IReadOnlyList<OpcaoAnalise> Opcoes)
{
    public static DadosAnalise Criar(RespostaComparacao comparacao)
    {
        var opcoes = comparacao.Classificacao.Select((item, indice) => new OpcaoAnalise
        {
            Numero = indice + 1,
            Posicao = item.Posicao,
            Preco = item.Orcamento.Preco,
            PrazoEntregaDias = item.Orcamento.PrazoEntregaDias,
            GarantiaMeses = item.Orcamento.GarantiaMeses,
            Pontuacao = item.Pontuacao
        }).ToArray();
        return new DadosAnalise(comparacao.Perfil.Criterios, opcoes);
    }
}
