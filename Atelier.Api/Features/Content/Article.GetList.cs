using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Content;

public record ArticleListItemDto(
    int Id,
    string Title,
    string Slug,
    string? Excerpt,
    string? CoverImageUrl,
    DateTime? PublishedAt,
    string? DirectionName,
    string? DirectionSlug,
    string? AuthorName);

public record GetArticlesQuery(string? DirectionSlug) : IRequest<IReadOnlyList<ArticleListItemDto>>;

public sealed class GetArticlesHandler(AtelierDbContext db)
    : IRequestHandler<GetArticlesQuery, IReadOnlyList<ArticleListItemDto>>
{
    public async Task<IReadOnlyList<ArticleListItemDto>> HandleAsync(
        GetArticlesQuery request,
        CancellationToken ct = default)
    {
        var query = db.Articles
            .AsNoTracking()
            .Where(a => a.IsPublished);

        if (!string.IsNullOrWhiteSpace(request.DirectionSlug))
            query = query.Where(a => a.Direction != null && a.Direction.Slug == request.DirectionSlug);

        return await query
            .OrderByDescending(a => a.PublishedAt)
            .ThenByDescending(a => a.CreatedAt)
            .Select(a => new ArticleListItemDto(
                a.Id,
                a.Title,
                a.Slug,
                a.Excerpt,
                a.CoverImageUrl,
                a.PublishedAt,
                a.Direction != null ? a.Direction.Name : null,
                a.Direction != null ? a.Direction.Slug : null,
                a.Author != null ? a.Author.FullName : null))
            .ToListAsync(ct);
    }
}