using System.Collections.Generic;
using System.Threading.Tasks;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Domain.Repositories;

public interface IUfRepository : IRepository
{
    Task<IEnumerable<Uf>> ObterTodosAsync();
    Task<IEnumerable<Uf>> ObterTodosPorRegiaoAsync(string regiao);
}