using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SCIO.Application.Authentication;
using SCIO.Infrastructure.Data;

namespace SCIO.Infrastructure.Authentication;

public static class ConfiguracaoContas
{
    public static IServiceCollection AdicionarContas(this IServiceCollection servicos)
    {
        servicos.AddIdentityCore<IdentityUser>(opcoes =>
        {
            opcoes.User.RequireUniqueEmail = true;
            opcoes.Password.RequiredLength = 8;
            opcoes.Lockout.AllowedForNewUsers = true;
            opcoes.Lockout.MaxFailedAccessAttempts = 5;
            opcoes.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        }).AddRoles<IdentityRole>().AddEntityFrameworkStores<ContextoBancoDados>();

        servicos.AddScoped<IServicoContas, ServicoContas>();
        return servicos;
    }
}
