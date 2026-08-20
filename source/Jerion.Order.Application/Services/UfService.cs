using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ardalis.Result;
using Ardalis.Result.FluentValidation;
using AutoMapper;
using Jerion.Order.Application.Interfaces;
using Jerion.Order.Application.Requests.UfRequests;
using Jerion.Order.Application.Responses;
using Jerion.Order.Domain.Repositories;

namespace Jerion.Order.Application.Services;

public class UfService(IMapper mapper, IUfRepository estadoRepository) : IUFService
{
    public async Task<Result<IEnumerable<UfResponse>>> ObterTodosAsync()
    {
        var estados = await estadoRepository.ObterTodosAsync();
        return Result.Success(mapper.Map<IEnumerable<UfResponse>>(estados));
    }

    public async Task<Result<IEnumerable<UfResponse>>> ObterTodosPorRegiaoAsync(ObterTodosPorRegiaoRequest request)
    {
        await request.ValidateAsync();
        if (!request.IsValid)
            return Result.Invalid(request.ValidationResult.AsErrors());

        var estados = await estadoRepository.ObterTodosPorRegiaoAsync(request.Regiao);
        return !estados.Any()
            ? Result.NotFound($"Nenhum estado encontrado pela região: {request.Regiao}")
            : Result.Success(mapper.Map<IEnumerable<UfResponse>>(estados));
    }
}