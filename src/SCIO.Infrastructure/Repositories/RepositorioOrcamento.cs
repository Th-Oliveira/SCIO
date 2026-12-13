using Microsoft.EntityFrameworkCore;
using SCIO.Domain.Entities;
using SCIO.Domain.Repositories;
using SCIO.Infrastructure.Data;

namespace SCIO.Infrastructure.Repositories;

public sealed class RepositorioOrcamento(ContextoBancoDados contexto) : IRepositorioOrcamento
{
    public async Task AdicionarAsync(Orcamento orcamento)
    {
        contexto.Orcamentos.Add(orcamento);
        await contexto.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Orcamento>> ListarDaCotacaoAsync(Guid cotacaoId)
    {
        return await contexto.Orcamentos.AsNoTracking()
            .Where(orcamento => orcamento.CotacaoId == cotacaoId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Orcamento>> ListarDoFornecedorAsync(Guid cotacaoId, string usuarioId)
    {
        var consulta = from orcamento in contexto.Orcamentos.AsNoTracking()
                       join fornecedor in contexto.Fornecedores on orcamento.FornecedorId equals fornecedor.Id
                       where orcamento.CotacaoId == cotacaoId && fornecedor.UsuarioId == usuarioId
                       select orcamento;

        return await consulta.ToListAsync();
    }
}
