using System.Collections.Generic;
using System.Threading.Tasks;
using Ardalis.Result;
using AutoMapper;
using Jerion.Order.Application.Interfaces;
using Jerion.Order.Application.Responses;
using Jerion.Order.Domain.Repositories;

namespace Jerion.Order.Application.Services;

public class RegiaoService(IMapper mapper, IRegiaoRepository regiaoRepository) : IRegiaoService
{
    public async Task<Result<IEnumerable<RegiaoResponse>>> ObterTodosAsync()
    {
        var regioes = await regiaoRepository.ObterTodosAsync();
        return Result.Success(mapper.Map<IEnumerable<RegiaoResponse>>(regioes));
    }
}