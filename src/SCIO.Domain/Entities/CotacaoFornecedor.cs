namespace SCIO.Domain.Entities;

public class CotacaoFornecedor
{
    public Guid CotacaoId { get; private set; }

    public Guid FornecedorId { get; private set; }

    private CotacaoFornecedor()
    {
    }

    public CotacaoFornecedor(Guid cotacaoId, Guid fornecedorId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(
            cotacaoId, Guid.Empty);

        ArgumentOutOfRangeException.ThrowIfEqual(
            fornecedorId, Guid.Empty);

        CotacaoId = cotacaoId;
        FornecedorId = fornecedorId;
    }
}