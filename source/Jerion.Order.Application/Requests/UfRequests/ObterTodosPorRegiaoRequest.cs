using System.Threading.Tasks;
using Jerion.Order.Shared;
using Jerion.Order.Shared.Messages;

namespace Jerion.Order.Application.Requests.UfRequests;

public class ObterTodosPorRegiaoRequest(string regiao) : BaseRequestWithValidation
{
    public string Regiao { get; } = regiao;

    public override async Task ValidateAsync() =>
        ValidationResult = await LazyValidator.ValidateAsync<ObterTodosPorRegiaoRequestValidator, ObterTodosPorRegiaoRequest>(this);
}