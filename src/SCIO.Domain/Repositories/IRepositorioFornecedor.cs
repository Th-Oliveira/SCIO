using SCIO.Domain.Entities;

namespace SCIO.Domain.Repositories;

public interface IRepositorioFornecedor
{
    Task AdicionarAsync(Fornecedor fornecedor);
    Task<Fornecedor?> BuscarAsync(Guid fornecedorId);
    Task<IReadOnlyList<Fornecedor>> ListarAsync();
}
