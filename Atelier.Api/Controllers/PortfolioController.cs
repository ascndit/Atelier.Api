using Atelier.Api.Abstraction;
using Atelier.Api.Features.Portfolio;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[ApiController]
[Route("api/works")]
public sealed class PortfolioController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Получить список выполненных работ с фильтром по направлению")]
    public async Task<ActionResult<IReadOnlyList<WorkListItemDto>>> GetWorks(
        [FromQuery] string? directionSlug,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetWorksQuery(directionSlug), ct);
        return Ok(result);
    }

    [HttpGet("{slug}")]
    [EndpointSummary("Получить детальную карточку выполненной работы с галереей и отзывом")]
    public async Task<ActionResult<WorkDetailsDto>> GetWorkBySlug(
        string slug,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetWorkBySlugQuery(slug), ct);
        return result is null
            ? NotFound(new { message = $"Работа '{slug}' не найдена." })
            : Ok(result);
    }
}