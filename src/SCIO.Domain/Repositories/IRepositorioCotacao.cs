using SCIO.Domain.Entities;

namespace SCIO.Domain.Repositories;

public interface IRepositorioCotacao
{
    Task AdicionarAsync(Cotacao cotacao);
    Task<Cotacao?> BuscarAsync(Guid cotacaoId);
    Task<IReadOnlyList<Cotacao>> ListarDoSolicitanteAsync(string solicitanteId);
    Task<IReadOnlyList<Cotacao>> ListarDoFornecedorAsync(string usuarioId);
    Task<Fornecedor?> BuscarFornecedorVinculadoAsync(Guid cotacaoId, Guid fornecedorId);
    Task VincularAsync(CotacaoFornecedor vinculo);
}
