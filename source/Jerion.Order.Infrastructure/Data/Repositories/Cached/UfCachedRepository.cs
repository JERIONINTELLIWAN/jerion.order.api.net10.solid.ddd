using System.Collections.Generic;
using System.Threading.Tasks;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.Repositories;
using Jerion.Order.Infrastructure.Data.Repositories.Common;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Infrastructure.Data.Repositories.Cached;

public class UfCachedRepository(ICacheService cacheService, IUfRepository repository)
    : CachedRepositoryBase<IUfRepository>(cacheService, repository), IUfRepository
{
    private const string RootName = nameof(IUfRepository);
    private const string ObterTodosCacheKey = $"{RootName}__{nameof(ObterTodosAsync)}";
    private const string ObterTodosPorRegiaoCacheKey = $"{RootName}__{nameof(ObterTodosPorRegiaoAsync)}__{{0}}";

    public async Task<IEnumerable<Uf>> ObterTodosAsync() =>
        await CacheService.GetOrCreateAsync(ObterTodosCacheKey, () => Repository.ObterTodosAsync());

    public async Task<IEnumerable<Uf>> ObterTodosPorRegiaoAsync(string regiao)
    {
        var cacheKey = string.Format(ObterTodosPorRegiaoCacheKey, regiao);
        return await CacheService.GetOrCreateAsync(cacheKey, () => Repository.ObterTodosPorRegiaoAsync(regiao));
    }
}