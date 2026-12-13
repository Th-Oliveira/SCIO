using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SCIO.Domain.Entities;
using SCIO.Domain.Exceptions;
using SCIO.Domain.Repositories;
using SCIO.Infrastructure.Data;

namespace SCIO.Infrastructure.Repositories;

public sealed class RepositorioCotacao(ContextoBancoDados contexto) : IRepositorioCotacao
{
    public async Task AdicionarAsync(Cotacao cotacao)
    {
        contexto.Cotacoes.Add(cotacao);
        await contexto.SaveChangesAsync();
    }

    public Task<Cotacao?> BuscarAsync(Guid cotacaoId)
    {
        return contexto.Cotacoes.AsNoTracking().SingleOrDefaultAsync(cotacao => cotacao.Id == cotacaoId);
    }

    public async Task<IReadOnlyList<Cotacao>> ListarDoSolicitanteAsync(string solicitanteId)
    {
        return await contexto.Cotacoes.AsNoTracking()
            .Where(cotacao => cotacao.SolicitanteId == solicitanteId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Cotacao>> ListarDoFornecedorAsync(string usuarioId)
    {
        var consulta = from vinculo in contexto.CotacoesFornecedores
                       join fornecedor in contexto.Fornecedores on vinculo.FornecedorId equals fornecedor.Id
                       where fornecedor.UsuarioId == usuarioId
                       select vinculo.CotacaoId;

        return await contexto.Cotacoes.AsNoTracking()
            .Where(cotacao => consulta.Contains(cotacao.Id))
            .ToListAsync();
    }

    public Task<Fornecedor?> BuscarFornecedorVinculadoAsync(Guid cotacaoId, Guid fornecedorId)
    {
        var consulta = from vinculo in contexto.CotacoesFornecedores
                       join fornecedor in contexto.Fornecedores on vinculo.FornecedorId equals fornecedor.Id
                       where vinculo.CotacaoId == cotacaoId && vinculo.FornecedorId == fornecedorId
                       select fornecedor;

        return consulta.AsNoTracking().SingleOrDefaultAsync();
    }

    public async Task VincularAsync(CotacaoFornecedor vinculo)
    {
        contexto.CotacoesFornecedores.Add(vinculo);

        try
        {
            await contexto.SaveChangesAsync();
        }
        catch (DbUpdateException excecao) when (excecao.InnerException is SqliteException { SqliteExtendedErrorCode: 1555 or 2067 })
        {
            throw new ConflitoDeNegocioException("Fornecedor já vinculado à cotação.");
        }
    }
}
