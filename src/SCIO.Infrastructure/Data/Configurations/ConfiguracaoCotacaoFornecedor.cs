using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SCIO.Domain.Entities;

namespace SCIO.Infrastructure.Data.Configurations;

public class ConfiguracaoCotacaoFornecedor
    : IEntityTypeConfiguration<CotacaoFornecedor>
{
    public void Configure(
        EntityTypeBuilder<CotacaoFornecedor> entidade)
    {
        entidade.ToTable("CotacoesFornecedores");

        entidade.HasKey(vinculo => new
        {
            vinculo.CotacaoId,
            vinculo.FornecedorId
        });

        entidade.HasOne<Cotacao>()
            .WithMany()
            .HasForeignKey(vinculo => vinculo.CotacaoId)
            .OnDelete(DeleteBehavior.Restrict);

        entidade.HasOne<Fornecedor>()
            .WithMany()
            .HasForeignKey(vinculo => vinculo.FornecedorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}