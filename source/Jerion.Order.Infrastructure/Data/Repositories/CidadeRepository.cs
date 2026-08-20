using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.Repositories;
using Jerion.Order.Infrastructure.Data.Context;
using Jerion.Order.Infrastructure.Data.Repositories.Common;

namespace Jerion.Order.Infrastructure.Data.Repositories;

public class CidadeRepository(JerionContext context) : RepositoryBase<Cidade>(context), ICidadeRepository
{
    public async Task<Cidade> ObterPorIbgeAsync(int ibge) =>
        await DbSet
            .AsNoTrackingWithIdentityResolution()
            .Include(c => c.Estado)
            .ThenInclude(e => e.Regiao)
            .FirstOrDefaultAsync(c => c.Ibge == ibge);

    public async Task<IEnumerable<Cidade>> ObterTodosPorUfAsync(string uf) =>
        await DbSet
            .AsNoTrackingWithIdentityResolution()
            .Include(c => c.Estado)
            .ThenInclude(e => e.Regiao)
            .Where(c => c.Estado.UF == uf)
            .OrderBy(c => c.Nome)
            .ThenBy(c => c.Ibge)
            .ToListAsync();
}