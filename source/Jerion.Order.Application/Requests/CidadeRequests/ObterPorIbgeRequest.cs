using System.Threading.Tasks;
using Jerion.Order.Shared;
using Jerion.Order.Shared.Messages;

namespace Jerion.Order.Application.Requests.CidadeRequests;

public class ObterPorIbgeRequest(int ibge) : BaseRequestWithValidation
{
    public int Ibge { get; } = ibge;

    public override async Task ValidateAsync() =>
        ValidationResult = await LazyValidator.ValidateAsync<ObterPorIbgeRequestValidator, ObterPorIbgeRequest>(this);
}