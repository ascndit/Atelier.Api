using System.Security.Claims;
using Atelier.Api.Abstraction;
using Atelier.Api.Features.Admin.Content;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/admin")]
public sealed class AdminContentController(IDispatcher dispatcher) : ControllerBase
{
    // --- Статьи ---
    [HttpPost("articles")]
    [EndpointSummary("Создать статью блога")]
    public async Task<IActionResult> CreateArticle([FromBody] UpsertArticleCommand command, CancellationToken ct)
    {
        var authorId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : (int?)null;
        var result = await dispatcher.SendAsync(command with { Id = null, AuthorId = authorId }, ct);
        return HandleResult(result, isCreate: true);
    }

    [HttpPut("articles/{id:int}")]
    [EndpointSummary("Обновить статью блога")]
    public async Task<IActionResult> UpdateArticle(int id, [FromBody] UpsertArticleCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        return HandleResult(result, isCreate: false);
    }

    [HttpDelete("articles/{id:int}")]
    [EndpointSummary("Удалить статью блога")]
    public async Task<IActionResult> DeleteArticle(int id, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new DeleteArticleCommand(id), ct);
        return HandleResult(result, isCreate: false);
    }

    // --- FAQ ---
    [HttpPost("faq")]
    [EndpointSummary("Добавить вопрос-ответ в FAQ")]
    public async Task<IActionResult> CreateFaq([FromBody] UpsertFaqCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = null }, ct);
        return HandleResult(result, isCreate: true);
    }

    [HttpPut("faq/{id:int}")]
    [EndpointSummary("Обновить вопрос-ответ в FAQ")]
    public async Task<IActionResult> UpdateFaq(int id, [FromBody] UpsertFaqCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        return HandleResult(result, isCreate: false);
    }

    [HttpDelete("faq/{id:int}")]
    [EndpointSummary("Удалить вопрос-ответ из FAQ")]
    public async Task<IActionResult> DeleteFaq(int id, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new DeleteFaqCommand(id), ct);
        return HandleResult(result, isCreate: false);
    }

    // --- Контентные блоки ---
    [HttpPut("content-blocks/{id:int}")]
    [EndpointSummary("Обновить текстовый блок сайта (hero, о компании и др.)")]
    public async Task<IActionResult> UpdateContentBlock(int id, [FromBody] UpdateContentBlockCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        return HandleResult(result, isCreate: false);
    }

    // --- Контакты и офисы ---
    [HttpPost("contacts")]
    [EndpointSummary("Добавить офис или контактную точку")]
    public async Task<IActionResult> CreateContact([FromBody] UpsertSiteContactCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = null }, ct);
        return HandleResult(result, isCreate: true);
    }

    [HttpPut("contacts/{id:int}")]
    [EndpointSummary("Обновить данные офиса или контакты")]
    public async Task<IActionResult> UpdateContact(int id, [FromBody] UpsertSiteContactCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        return HandleResult(result, isCreate: false);
    }

    [HttpDelete("contacts/{id:int}")]
    [EndpointSummary("Удалить офис или контактную точку")]
    public async Task<IActionResult> DeleteContact(int id, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new DeleteSiteContactCommand(id), ct);
        return HandleResult(result, isCreate: false);
    }

    private IActionResult HandleResult(MutationResult result, bool isCreate)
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