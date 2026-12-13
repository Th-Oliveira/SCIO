using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SCIO.Application.Authentication;
using SCIO.Domain.Entities;

namespace SCIO.Infrastructure.Data;

public class ContextoBancoDados : IdentityDbContext<IdentityUser>
{
    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();

    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();

    public DbSet<CotacaoFornecedor> CotacoesFornecedores => Set<CotacaoFornecedor>();

    public DbSet<Orcamento> Orcamentos => Set<Orcamento>();

    public ContextoBancoDados(DbContextOptions<ContextoBancoDados> opcoes)
        : base(opcoes)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        base.OnModelCreating(modelo);
        modelo.ApplyConfigurationsFromAssembly(typeof(ContextoBancoDados).Assembly);
        modelo.Entity<IdentityRole>().HasData(
            CriarPerfil("scio-solicitante", PerfisUsuario.Solicitante),
            CriarPerfil("scio-fornecedor", PerfisUsuario.Fornecedor));
    }

    private static IdentityRole CriarPerfil(string id, string nome)
    {
        return new IdentityRole
        {
            Id = id,
            Name = nome,
            NormalizedName = nome.ToUpperInvariant(),
            ConcurrencyStamp = id
        };
    }
}
