using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Content;

public record ArticleDetailsDto(
    int Id,
    string Title,
    string Slug,
    string? Excerpt,
    string Content,
    string? CoverImageUrl,
    DateTime? PublishedAt,
    string? DirectionName,
    string? DirectionSlug,
    string? AuthorName);

public record GetArticleBySlugQuery(string Slug) : IRequest<ArticleDetailsDto?>;

public sealed class GetArticleBySlugHandler(AtelierDbContext db)
    : IRequestHandler<GetArticleBySlugQuery, ArticleDetailsDto?>
{
    public async Task<ArticleDetailsDto?> HandleAsync(
        GetArticleBySlugQuery request,
        CancellationToken ct = default)
    {
        return await db.Articles
            .AsNoTracking()
            .Where(a => a.Slug == request.Slug && a.IsPublished)
            .Select(a => new ArticleDetailsDto(
                a.Id,
                a.Title,
                a.Slug,
                a.Excerpt,
                a.Content,
                a.CoverImageUrl,
                a.PublishedAt,
                a.Direction != null ? a.Direction.Name : null,
                a.Direction != null ? a.Direction.Slug : null,
                a.Author != null ? a.Author.FullName : null))
            .FirstOrDefaultAsync(ct);
    }
}