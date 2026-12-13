using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SCIO.Domain.Entities;

namespace SCIO.Infrastructure.Data.Configurations;

public class ConfiguracaoFornecedor
    : IEntityTypeConfiguration<Fornecedor>
{
    public void Configure(EntityTypeBuilder<Fornecedor> entidade)
    {
        entidade.ToTable("Fornecedores");

        entidade.HasKey(fornecedor => fornecedor.Id);

        entidade.Property(fornecedor => fornecedor.Nome)
            .IsRequired();

        entidade.Property(fornecedor => fornecedor.UsuarioId)
            .IsRequired(false);
    }
}