namespace SCIO.Domain.ValueObjects;

public sealed record DadosOrcamento
{
    public required Guid FornecedorId { get; init; }

    public required decimal Preco { get; init; }

    public required int PrazoEntregaDias { get; init; }

    public required int GarantiaMeses { get; init; }
}