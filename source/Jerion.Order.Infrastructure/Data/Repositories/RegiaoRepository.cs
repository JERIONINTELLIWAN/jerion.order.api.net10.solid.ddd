using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.Repositories;
using Jerion.Order.Infrastructure.Data.Context;
using Jerion.Order.Infrastructure.Data.Repositories.Common;

namespace Jerion.Order.Infrastructure.Data.Repositories;

public class RegiaoRepository(JerionContext context) : RepositoryBase<Regiao>(context), IRegiaoRepository
{
    public async Task<IEnumerable<Regiao>> ObterTodosAsync() =>
        await DbSet.AsNoTracking().OrderBy(r => r.Nome).ToListAsync();
}