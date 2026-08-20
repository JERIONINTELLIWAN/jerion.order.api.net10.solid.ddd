using System.Collections.Generic;
using System.Threading.Tasks;
using Ardalis.Result;
using Jerion.Order.Application.Responses;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Application.Interfaces;

public interface IRegiaoService : IAppService
{
    Task<Result<IEnumerable<RegiaoResponse>>> ObterTodosAsync();
}