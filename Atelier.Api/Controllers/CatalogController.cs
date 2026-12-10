using Atelier.Api.Abstraction;
using Atelier.Api.Features.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class CatalogController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("directions")]
    [EndpointSummary("Получить список активных направлений деятельности")]
    public async Task<ActionResult<IReadOnlyList<DirectionDto>>> GetDirections(CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetAllDirectionsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("directions/{slug}/categories")]
    [EndpointSummary("Получить категории выбранного направления")]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategoriesByDirection(
        string slug,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetCategoriesByDirectionQuery(slug), ct);
        return result is null
            ? NotFound(new { message = $"Направление '{slug}' не найдено." })
            : Ok(result);
    }

    [HttpGet("projects")]
    [EndpointSummary("Получить список проектов каталога с опциональными фильтрами")]
    public async Task<ActionResult<IReadOnlyList<ProjectListItemDto>>> GetProjects(
        [FromQuery] string? directionSlug,
        [FromQuery] string? categorySlug,
        [FromQuery] bool? featuredOnly,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(
            new GetProjectsQuery(directionSlug, categorySlug, featuredOnly),
            ct);
        return Ok(result);
    }

    [HttpGet("projects/{slug}")]
    [EndpointSummary("Получить подробную карточку проекта с фото и характеристиками")]
    public async Task<ActionResult<ProjectDetailsDto>> GetProjectBySlug(
        string slug,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetProjectBySlugQuery(slug), ct);
        return result is null
            ? NotFound(new { message = $"Проект '{slug}' не найден." })
            : Ok(result);
    }
}