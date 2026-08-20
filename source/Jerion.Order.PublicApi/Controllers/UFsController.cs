using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Jerion.Order.Application.Interfaces;
using Jerion.Order.Application.Requests.UfRequests;
using Jerion.Order.Application.Responses;
using Jerion.Order.PublicApi.Extensions;
using Jerion.Order.PublicApi.Models;

namespace Jerion.Order.PublicApi.Controllers;

[Route("api/[controller]")]
[ApiVersion("1.0")]
[ApiController]
public class UFsController(IUFService ufService) : ControllerBase
{
    /// <summary>
    /// Obtém uma lista com todos os estados.
    /// </summary>
    /// <response code="200">Retorna a lista de estados.</response>
    /// <response code="400">Retorna lista de erros, se a requisição for inválida.</response>
    [HttpGet]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UfResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObterTodosAsync() =>
        (await ufService.ObterTodosAsync()).ToActionResult();

    /// <summary>
    /// Obtém uma lista de estados pelo nome da região.
    /// </summary>
    /// <param name="regiao">Nome da região, exemplo: Norte, Nordeste, Sudeste, Sul e Centro-Oeste.</param>
    /// <response code="200">Retorna a cidade.</response>
    /// <response code="400">Retorna lista de erros, se a requisição for inválida.</response>
    /// <response code="404">Quando nenhum estado é encontrado pelo nome da região fornecida.</response>
    [HttpGet("{regiao}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UfResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObterPorIbgeAsync([FromRoute] string regiao) =>
        (await ufService.ObterTodosPorRegiaoAsync(new ObterTodosPorRegiaoRequest(regiao))).ToActionResult();
}