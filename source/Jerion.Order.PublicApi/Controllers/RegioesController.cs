using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Jerion.Order.Application.Interfaces;
using Jerion.Order.Application.Responses;
using Jerion.Order.PublicApi.Extensions;
using Jerion.Order.PublicApi.Models;

namespace Jerion.Order.PublicApi.Controllers;

[Route("api/[controller]")]
[ApiVersion("1.0")]
[ApiController]
public class RegioesController(IRegiaoService regiaoService) : ControllerBase
{
    /// <summary>
    /// Obtém uma lista com todas as regiões.
    /// </summary>
    /// <response code="200">Retorna a lista de regiões.</response>
    [HttpGet]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RegiaoResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ObterTodosAsync() =>
        (await regiaoService.ObterTodosAsync()).ToActionResult();
}