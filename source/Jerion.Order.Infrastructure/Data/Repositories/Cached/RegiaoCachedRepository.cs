using System.Collections.Generic;
using System.Threading.Tasks;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.Repositories;
using Jerion.Order.Infrastructure.Data.Repositories.Common;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Infrastructure.Data.Repositories.Cached;

public class RegiaoCachedRepository(ICacheService cacheService, IRegiaoRepository repository)
    : CachedRepositoryBase<IRegiaoRepository>(cacheService, repository), IRegiaoRepository
{
    private const string RootName = nameof(IRegiaoRepository);
    private const string ObterTodosCacheKey = $"{RootName}__{nameof(ObterTodosAsync)}";

    public async Task<IEnumerable<Regiao>> ObterTodosAsync() =>
        await CacheService.GetOrCreateAsync(ObterTodosCacheKey, () => Repository.ObterTodosAsync());
}