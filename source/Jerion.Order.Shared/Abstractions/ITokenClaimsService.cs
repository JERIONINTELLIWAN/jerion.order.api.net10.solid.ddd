using System.Security.Claims;
using Jerion.Order.Shared.Records;

namespace Jerion.Order.Shared.Abstractions;

public interface ITokenClaimsService
{
    AccessToken GenerateAccessToken(Claim[] claims);
    string GenerateRefreshToken();
}