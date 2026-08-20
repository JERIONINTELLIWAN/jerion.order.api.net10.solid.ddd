using System.Threading.Tasks;
using Jerion.Order.Shared;
using Jerion.Order.Shared.Messages;

namespace Jerion.Order.Application.Requests.CidadeRequests;

public class ObterTodosPorUfRequest(string uf) : BaseRequestWithValidation
{
    public string Uf { get; } = uf;

    public override async Task ValidateAsync() =>
        ValidationResult = await LazyValidator.ValidateAsync<ObterTodosPorUfRequestValidator, ObterTodosPorUfRequest>(this);
}