using Atelier.Api.Abstraction;
using Atelier.Api.Features.Admin.Portfolio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/admin/works")]
public sealed class AdminPortfolioController(IDispatcher dispatcher) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Добавить выполненную работу в портфолио")]
    public async Task<IActionResult> CreateWork([FromBody] UpsertWorkCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = null }, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status201Created, new { id = result.EntityId });
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить карточку выполненной работы и её галерею")]
    public async Task<IActionResult> UpdateWork(int id, [FromBody] UpsertWorkCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        if (!result.Found)
            return NotFound(new { message = $"Работа с ID {id} не найдена." });
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return ValidationProblem(ModelState);
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить работу из портфолио")]
    public async Task<IActionResult> DeleteWork(int id, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new DeleteWorkCommand(id), ct);
        return result.Found ? NoContent() : NotFound(new { message = $"Работа с ID {id} не найдена." });
    }
}