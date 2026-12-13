using SCIO.Domain.Entities;
using SCIO.Domain.Repositories;

namespace SCIO.Application.Services;

public sealed class ServicoFornecedor(IRepositorioFornecedor repositorio)
{
    public async Task<Fornecedor> CadastrarAsync(string nome, string? usuarioId = null)
    {
        var fornecedor = new Fornecedor(nome, usuarioId);
        await repositorio.AdicionarAsync(fornecedor);
        return fornecedor;
    }

    public Task<IReadOnlyList<Fornecedor>> ListarAsync()
    {
        return repositorio.ListarAsync();
    }
}
