using SCIO.Domain.ValueObjects;

namespace SCIO.Domain.Entities;

public class Orcamento
{
    public Guid Id { get; private set; }

    public Guid CotacaoId { get; private set; }

    public Guid FornecedorId { get; private set; }

    public decimal Preco { get; private set; }

    public int PrazoEntregaDias { get; private set; }

    public int GarantiaMeses { get; private set; }

    public DateTimeOffset DataCriacao { get; private set; }

    private Orcamento()
    {
    }

    public Orcamento(Guid cotacaoId, DadosOrcamento dados)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            cotacaoId, Guid.Empty);

        ArgumentNullException.ThrowIfNull(dados);

        ValidarDados(dados);

        Id = Guid.NewGuid();
        CotacaoId = cotacaoId;
        FornecedorId = dados.FornecedorId;
        Preco = dados.Preco;
        PrazoEntregaDias = dados.PrazoEntregaDias;
        GarantiaMeses = dados.GarantiaMeses;
        DataCriacao = DateTimeOffset.UtcNow;
    }

    private static void ValidarDados(DadosOrcamento dados)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            dados.FornecedorId, Guid.Empty);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            dados.Preco);

        ArgumentOutOfRangeException.ThrowIfNegative(
            dados.PrazoEntregaDias);

        ArgumentOutOfRangeException.ThrowIfNegative(
            dados.GarantiaMeses);
    }
}