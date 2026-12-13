using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SCIO.Infrastructure.Data;

namespace SCIO.Infrastructure;

public static class ConfiguracaoInfraestrutura
{
    public static IServiceCollection AdicionarPersistencia(
        this IServiceCollection servicos,
        string caminhoBanco)
    {
        var conexao = new SqliteConnectionStringBuilder
        {
            DataSource = caminhoBanco,
            ForeignKeys = true
        };

        servicos.AddDbContext<ContextoBancoDados>(opcoes =>
            opcoes.UseSqlite(conexao.ToString()));

        return servicos;
    }
}