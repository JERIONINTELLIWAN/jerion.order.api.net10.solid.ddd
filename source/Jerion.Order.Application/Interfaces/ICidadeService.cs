using System.Collections.Generic;
using System.Threading.Tasks;
using Ardalis.Result;
using Jerion.Order.Application.Requests.CidadeRequests;
using Jerion.Order.Application.Responses;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Application.Interfaces;

public interface ICidadeService : IAppService
{
    Task<Result<CidadeResponse>> ObterPorIbgeAsync(ObterPorIbgeRequest request);
    Task<Result<IEnumerable<CidadeResponse>>> ObterTodosPorUfAsync(ObterTodosPorUfRequest request);
}