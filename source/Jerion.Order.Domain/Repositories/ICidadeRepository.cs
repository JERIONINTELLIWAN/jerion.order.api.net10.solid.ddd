using System.Collections.Generic;
using System.Threading.Tasks;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Domain.Repositories;

public interface ICidadeRepository : IRepository
{
    Task<Cidade> ObterPorIbgeAsync(int ibge);
    Task<IEnumerable<Cidade>> ObterTodosPorUfAsync(string uf);
}