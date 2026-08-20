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

        builder.Property(uf => uf.RegiaoId)
            .IsRequired();

        builder.Property(uf => uf.Nome)
            .IsRequired()
            .HasMaxLength(75)
            .IsUnicode(false);

        builder.Property(uf => uf.UF)
            .IsRequired()
            .HasMaxLength(2)
            .IsUnicode(false)
            .IsFixedLength();

        builder.HasIndex(uf => uf.UF)
            .IsUnique();

        builder.HasOne(uf => uf.Regiao)
            .WithMany(regiao => regiao.Estados)
            .HasForeignKey(uf => uf.RegiaoId);
    }
}