using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SCIO.Domain.Entities;

namespace SCIO.Infrastructure.Data.Configurations;

public class ConfiguracaoOrcamento
    : IEntityTypeConfiguration<Orcamento>
{
    public void Configure(EntityTypeBuilder<Orcamento> entidade)
    {
        entidade.ToTable("Orcamentos");

        entidade.HasKey(orcamento => orcamento.Id);

        entidade.Property(orcamento => orcamento.Preco)
            .IsRequired();

        entidade.Property(orcamento => orcamento.PrazoEntregaDias)
            .IsRequired();

        entidade.Property(orcamento => orcamento.GarantiaMeses)
            .IsRequired();

        entidade.Property(orcamento => orcamento.DataCriacao)
            .IsRequired();

        entidade.HasOne<CotacaoFornecedor>()
            .WithMany()
            .HasForeignKey(orcamento => new
            {
                orcamento.CotacaoId,
                orcamento.FornecedorId
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}