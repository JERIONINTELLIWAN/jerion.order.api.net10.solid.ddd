using FluentValidation;

namespace Jerion.Order.Application.Requests.UfRequests;

public class ObterTodosPorRegiaoRequestValidator : AbstractValidator<ObterTodosPorRegiaoRequest>
{
    public ObterTodosPorRegiaoRequestValidator() =>
        RuleFor(req => req.Regiao).NotEmpty().MaximumLength(15);
}