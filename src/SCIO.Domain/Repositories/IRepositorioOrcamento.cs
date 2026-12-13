using SCIO.Domain.Entities;

namespace SCIO.Domain.Repositories;

public interface IRepositorioOrcamento
{
    Task AdicionarAsync(Orcamento orcamento);
    Task<IReadOnlyList<Orcamento>> ListarDaCotacaoAsync(Guid cotacaoId);
    Task<IReadOnlyList<Orcamento>> ListarDoFornecedorAsync(Guid cotacaoId, string usuarioId);
}
