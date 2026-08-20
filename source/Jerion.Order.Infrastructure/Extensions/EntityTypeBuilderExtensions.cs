using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Infrastructure.Extensions;

public static class EntityTypeBuilderExtensions
{
    /// <summary>
    /// Configuração da entidade base <see cref="BaseEntity" />.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public static void ConfigureBaseEntity<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : BaseEntity
    {
        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Id)
            .IsRequired()
            .ValueGeneratedNever();
    }
}