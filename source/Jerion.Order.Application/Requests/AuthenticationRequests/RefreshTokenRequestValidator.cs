using FluentValidation;

namespace Jerion.Order.Application.Requests.AuthenticationRequests;

public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator() =>
        RuleFor(req => req.Token).NotEmpty();
}