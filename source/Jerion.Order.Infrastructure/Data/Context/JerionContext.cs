using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Options;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Infrastructure.Extensions;
using Jerion.Order.Shared.AppSettings;

namespace Jerion.Order.Infrastructure.Data.Context;

public sealed class JerionContext(DbContextOptions<JerionContext> dbOptions) : DbContext(dbOptions)
{
    private readonly string _collation;

    public JerionContext(IOptions<ConnectionStrings> options, DbContextOptions<JerionContext> dbOptions)
        : this(dbOptions)
    {
        _collation = options.Value.Collation;
    }

    public override ChangeTracker ChangeTracker
    {
        get
        {
            base.ChangeTracker.LazyLoadingEnabled = false;
            base.ChangeTracker.CascadeDeleteTiming = CascadeTiming.OnSaveChanges;
            base.ChangeTracker.CascadeDeleteTiming = CascadeTiming.OnSaveChanges;
            return base.ChangeTracker;
        }
    }

    public DbSet<Cidade> Cidades => Set<Cidade>();
    public DbSet<Uf> Estados => Set<Uf>();
    public DbSet<Regiao> Regioes => Set<Regiao>();
    public DbSet<Token> Tokens => Set<Token>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (!string.IsNullOrWhiteSpace(_collation))
            modelBuilder.UseCollation(_collation);

        modelBuilder
            .ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly())
            .RemoveCascadeDeleteConvention();
    }
}