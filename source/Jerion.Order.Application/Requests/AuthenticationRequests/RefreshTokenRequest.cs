using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Jerion.Order.Shared;
using Jerion.Order.Shared.Messages;

namespace Jerion.Order.Application.Requests.AuthenticationRequests;

public class RefreshTokenRequest(string token) : BaseRequestWithValidation
{
    /// <summary>
    /// Token de atualização (RefreshToken)
    /// </summary>
    [Required]
    public string Token { get; } = token;

    public override async Task ValidateAsync() =>
        ValidationResult = await LazyValidator.ValidateAsync<RefreshTokenRequestValidator, RefreshTokenRequest>(this);
}