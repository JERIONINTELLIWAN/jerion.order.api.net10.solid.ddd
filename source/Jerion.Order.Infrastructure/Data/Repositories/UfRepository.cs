using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.Repositories;
using Jerion.Order.Infrastructure.Data.Context;
using Jerion.Order.Infrastructure.Data.Repositories.Common;

namespace Jerion.Order.Infrastructure.Data.Repositories;

public class UfRepository(JerionContext context) : RepositoryBase<Uf>(context), IUfRepository
{
    public async Task<IEnumerable<Uf>> ObterTodosAsync() =>
        await DbSet
            .AsNoTrackingWithIdentityResolution()
            .Include(e => e.Regiao)
            .OrderBy(e => e.Nome)
            .ToListAsync();

    public async Task<IEnumerable<Uf>> ObterTodosPorRegiaoAsync(string regiao) =>
        await DbSet
            .AsNoTrackingWithIdentityResolution()
            .Include(e => e.Regiao)
            .Where(e => e.Regiao.Nome == regiao)
            .OrderBy(e => e.Nome)
            .ToListAsync();
}