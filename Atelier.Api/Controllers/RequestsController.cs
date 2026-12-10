using Atelier.Api.Abstraction;
using Atelier.Api.Features.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[ApiController]
[Route("api/requests")]
public sealed class RequestsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Отправить новую заявку на расчёт или выезд замерщика")]
    [ProducesResponseType(typeof(CreatedCallbackRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreatedCallbackRequestDto>> CreateRequest(
        [FromBody] CreateCallbackRequestCommand command,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command, ct);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return ValidationProblem(ModelState);
        }

        return StatusCode(StatusCodes.Status201Created, result.Data);
    }
}