using SCIO.Domain.ValueObjects;

namespace SCIO.Application.DTOs;

public sealed record DadosCadastroOrcamento
{
    public required Guid CotacaoId { get; init; }
    public required Guid FornecedorId { get; init; }
    public required decimal Preco { get; init; }
    public required int PrazoEntregaDias { get; init; }
    public required int GarantiaMeses { get; init; }

    public DadosOrcamento ParaDadosDominio()
    {
        return new DadosOrcamento
        {
            FornecedorId = FornecedorId,
            Preco = Preco,
            PrazoEntregaDias = PrazoEntregaDias,
            GarantiaMeses = GarantiaMeses
        };
    }
}
