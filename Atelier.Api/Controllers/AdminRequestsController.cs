using Atelier.Api.Abstraction;
using Atelier.Api.Features.Admin.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/admin/requests")]
public sealed class AdminRequestsController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("statuses")]
    [EndpointSummary("Получить справочник статусов заявок")]
    public async Task<ActionResult<IReadOnlyList<RequestStatusDto>>> GetStatuses(CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetRequestStatusesQuery(), ct);
        return Ok(result);
    }

    [HttpGet]
    [EndpointSummary("Получить список всех заявок клиентов с фильтрацией")]
    public async Task<ActionResult<IReadOnlyList<AdminCallbackRequestDto>>> GetRequests(
        [FromQuery] string? statusCode,
        [FromQuery] int? directionId,
        [FromQuery] int? assignedAdminId,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(
            new GetAdminRequestsQuery(statusCode, directionId, assignedAdminId),
            ct);
        return Ok(result);
    }

    [HttpPatch("{id:int}")]
    [EndpointSummary("Обновить статус, ответственного менеджера и заметку по заявке")]
    public async Task<IActionResult> UpdateRequest(
        int id,
        [FromBody] UpdateCallbackRequestCommand command,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);

        if (!result.Found)
            return NotFound(new { message = $"Заявка с ID {id} не найдена." });

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return ValidationProblem(ModelState);
        }

        return NoContent();
    }
}