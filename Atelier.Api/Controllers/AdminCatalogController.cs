using Atelier.Api.Abstraction;
using Atelier.Api.Features.Admin.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/admin")]
public sealed class AdminCatalogController(IDispatcher dispatcher) : ControllerBase
{
    // --- Направления ---

    [HttpPost("directions")]
    [EndpointSummary("Создать новое направление деятельности")]
    public async Task<IActionResult> CreateDirection([FromBody] UpsertDirectionCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = null }, ct);
        return HandleMutation(result, isCreate: true);
    }

    [HttpPut("directions/{id:int}")]
    [EndpointSummary("Обновить направление деятельности")]
    public async Task<IActionResult> UpdateDirection(int id, [FromBody] UpsertDirectionCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        return HandleMutation(result, isCreate: false);
    }

    [HttpDelete("directions/{id:int}")]
    [EndpointSummary("Удалить направление деятельности")]
    public async Task<IActionResult> DeleteDirection(int id, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new DeleteDirectionCommand(id), ct);
        return HandleMutation(result, isCreate: false);
    }

    // --- Категории ---

    [HttpPost("categories")]
    [EndpointSummary("Создать новую категорию")]
    public async Task<IActionResult> CreateCategory([FromBody] UpsertCategoryCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = null }, ct);
        return HandleMutation(result, isCreate: true);
    }

    [HttpPut("categories/{id:int}")]
    [EndpointSummary("Обновить категорию")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpsertCategoryCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        return HandleMutation(result, isCreate: false);
    }

    [HttpDelete("categories/{id:int}")]
    [EndpointSummary("Удалить категорию")]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new DeleteCategoryCommand(id), ct);
        return HandleMutation(result, isCreate: false);
    }

    // --- Проекты ---

    [HttpPost("projects")]
    [EndpointSummary("Создать типовой проект с фотографиями и характеристиками")]
    public async Task<IActionResult> CreateProject([FromBody] UpsertProjectCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = null }, ct);
        return HandleMutation(result, isCreate: true);
    }

    [HttpPut("projects/{id:int}")]
    [EndpointSummary("Обновить типовой проект, его галерею и характеристики")]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] UpsertProjectCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        return HandleMutation(result, isCreate: false);
    }

    [HttpDelete("projects/{id:int}")]
    [EndpointSummary("Удалить типовой проект")]
    public async Task<IActionResult> DeleteProject(int id, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new DeleteProjectCommand(id), ct);
        return HandleMutation(result, isCreate: false);
    }

    private IActionResult HandleMutation(AdminMutationResult result, bool isCreate)
    {
        if (!result.Found)
            return NotFound(new { message = "Запись не найдена." });

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return ValidationProblem(ModelState);
        }

        return isCreate
            ? StatusCode(StatusCodes.Status201Created, new { id = result.EntityId })
            : NoContent();
    }
}