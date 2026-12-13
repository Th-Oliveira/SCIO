using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SCIO.Domain.Entities;

namespace SCIO.Infrastructure.Data.Configurations;

public class ConfiguracaoCotacao
    : IEntityTypeConfiguration<Cotacao>
{
    public void Configure(EntityTypeBuilder<Cotacao> entidade)
    {
        entidade.ToTable("Cotacoes");

        entidade.HasKey(cotacao => cotacao.Id);

        entidade.Property(cotacao => cotacao.SolicitanteId)
            .IsRequired();

        entidade.Property(cotacao => cotacao.Descricao)
            .IsRequired();

        entidade.Property(cotacao => cotacao.DataCriacao)
            .IsRequired();

        entidade.HasIndex(cotacao => cotacao.SolicitanteId);
    }
}