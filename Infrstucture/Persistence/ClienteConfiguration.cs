using Freigth_Offers_Manager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Freigth_Offers_Manager.Infrstucture.Persistence
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .HasColumnName("ClienteId");

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasColumnName("Nome");

            builder.Property(c => c.Contato)
                .HasColumnName("Contato");

            builder.Property(c => c.Observacao)
                .HasColumnName("Observacoes");

            builder.Property(c => c.Ativo)
                .IsRequired()
                .HasColumnName("Ativo");
        }
    }
}
