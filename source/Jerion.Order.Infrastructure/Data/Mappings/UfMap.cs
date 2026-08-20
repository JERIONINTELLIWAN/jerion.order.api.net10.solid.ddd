using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Infrastructure.Extensions;

namespace Jerion.Order.Infrastructure.Data.Mappings;

public class UfMap : IEntityTypeConfiguration<Uf>
{
    public void Configure(EntityTypeBuilder<Uf> builder)
    {
        builder.ConfigureBaseEntity();

        builder.Property(estado => estado.RegiaoId)
            .IsRequired();

        builder.Property(estado => estado.Nome)
            .IsRequired()
            .HasMaxLength(75)
            .IsUnicode(false);

        builder.Property(estado => estado.UF)
            .IsRequired()
            .HasMaxLength(2)
            .IsUnicode(false)
            .IsFixedLength();

        builder.HasIndex(estado => estado.UF)
            .IsUnique();

        builder.HasOne(estado => estado.Regiao)
            .WithMany(regiao => regiao.Estados)
            .HasForeignKey(estado => estado.RegiaoId);
    }
}