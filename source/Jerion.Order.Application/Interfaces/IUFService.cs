using System.Collections.Generic;
using System.Threading.Tasks;
using Ardalis.Result;
using Jerion.Order.Application.Requests.UfRequests;
using Jerion.Order.Application.Responses;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Application.Interfaces;

public interface IUFService : IAppService
{
    Task<Result<IEnumerable<UfResponse>>> ObterTodosAsync();
    Task<Result<IEnumerable<UfResponse>>> ObterTodosPorRegiaoAsync(ObterTodosPorRegiaoRequest request);
}