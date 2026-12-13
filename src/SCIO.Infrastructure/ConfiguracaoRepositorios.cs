using Microsoft.Extensions.DependencyInjection;
using SCIO.Domain.Repositories;
using SCIO.Infrastructure.Repositories;

namespace SCIO.Infrastructure;

public static class ConfiguracaoRepositorios
{
    public static IServiceCollection AdicionarRepositorios(this IServiceCollection servicos)
    {
        servicos.AddScoped<IRepositorioCotacao, RepositorioCotacao>();
        servicos.AddScoped<IRepositorioFornecedor, RepositorioFornecedor>();
        servicos.AddScoped<IRepositorioOrcamento, RepositorioOrcamento>();
        return servicos;
    }
}
