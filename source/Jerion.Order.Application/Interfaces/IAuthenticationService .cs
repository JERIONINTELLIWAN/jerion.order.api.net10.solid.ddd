using System.Threading.Tasks;
using Ardalis.Result;
using Jerion.Order.Application.Requests.AuthenticationRequests;
using Jerion.Order.Application.Responses;
using Jerion.Order.Shared.Abstractions;

namespace Jerion.Order.Application.Interfaces;

public interface IAuthenticationService : IAppService
{
    Task<Result<TokenResponse>> AuthenticateAsync(LogInRequest request);
    Task<Result<TokenResponse>> RefreshTokenAsync(RefreshTokenRequest request);
}