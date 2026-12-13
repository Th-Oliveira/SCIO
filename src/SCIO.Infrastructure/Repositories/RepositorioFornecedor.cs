using Microsoft.EntityFrameworkCore;
using SCIO.Domain.Entities;
using SCIO.Domain.Repositories;
using SCIO.Infrastructure.Data;

namespace SCIO.Infrastructure.Repositories;

public sealed class RepositorioFornecedor(ContextoBancoDados contexto) : IRepositorioFornecedor
{
    public async Task AdicionarAsync(Fornecedor fornecedor)
    {
        contexto.Fornecedores.Add(fornecedor);
        await contexto.SaveChangesAsync();
    }

    public Task<Fornecedor?> BuscarAsync(Guid fornecedorId)
    {
        return contexto.Fornecedores.AsNoTracking().SingleOrDefaultAsync(fornecedor => fornecedor.Id == fornecedorId);
    }

    public async Task<IReadOnlyList<Fornecedor>> ListarAsync()
    {
        return await contexto.Fornecedores.AsNoTracking().OrderBy(fornecedor => fornecedor.Nome).ToListAsync();
    }
}
