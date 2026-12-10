using Atelier.Api.Abstraction;
using Atelier.Api.Features.Content;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class ContentController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("articles")]
    [EndpointSummary("Получить список опубликованных статей блога")]
    public async Task<ActionResult<IReadOnlyList<ArticleListItemDto>>> GetArticles(
        [FromQuery] string? directionSlug,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetArticlesQuery(directionSlug), ct);
        return Ok(result);
    }

    [HttpGet("articles/{slug}")]
    [EndpointSummary("Получить полный текст статьи по slug")]
    public async Task<ActionResult<ArticleDetailsDto>> GetArticleBySlug(
        string slug,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetArticleBySlugQuery(slug), ct);
        return result is null
            ? NotFound(new { message = $"Статья '{slug}' не найдена." })
            : Ok(result);
    }

    [HttpGet("faq")]
    [EndpointSummary("Получить список часто задаваемых вопросов")]
    public async Task<ActionResult<IReadOnlyList<FaqDto>>> GetFaqs(
        [FromQuery] string? directionSlug,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetFaqsQuery(directionSlug), ct);
        return Ok(result);
    }

    [HttpGet("content-blocks")]
    [EndpointSummary("Получить активные контентные блоки сайта (hero, о компании и др.)")]
    public async Task<ActionResult<IReadOnlyList<ContentBlockDto>>> GetContentBlocks(CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetContentBlocksQuery(), ct);
        return Ok(result);
    }

    [HttpGet("contacts")]
    [EndpointSummary("Получить список офисов и контактов компании")]
    public async Task<ActionResult<IReadOnlyList<SiteContactDto>>> GetContacts(CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetSiteContactsQuery(), ct);
        return Ok(result);
    }
}