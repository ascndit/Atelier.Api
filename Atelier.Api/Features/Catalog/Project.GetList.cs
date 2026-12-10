using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Catalog;

public record ProjectListItemDto(
    int Id,
    string Title,
    string Slug,
    string? ShortDescription,
    decimal? PriceFrom,
    int? ProductionDays,
    bool IsFeatured,
    string CategoryName,
    string CategorySlug,
    string DirectionName,
    string? MainImageUrl);

public record GetProjectsQuery(
    string? DirectionSlug,
    string? CategorySlug,
    bool? FeaturedOnly) : IRequest<IReadOnlyList<ProjectListItemDto>>;

public sealed class GetProjectsHandler(AtelierDbContext db)
    : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectListItemDto>>
{
    public async Task<IReadOnlyList<ProjectListItemDto>> HandleAsync(
        GetProjectsQuery request,
        CancellationToken ct = default)
    {
        var query = db.Projects
            .AsNoTracking()
            .Where(p => p.IsActive && p.Category.IsActive && p.Category.Direction.IsActive);

        if (!string.IsNullOrWhiteSpace(request.DirectionSlug))
            query = query.Where(p => p.Category.Direction.Slug == request.DirectionSlug);

        if (!string.IsNullOrWhiteSpace(request.CategorySlug))
            query = query.Where(p => p.Category.Slug == request.CategorySlug);

        if (request.FeaturedOnly == true)
            query = query.Where(p => p.IsFeatured);

        return await query
            .OrderBy(p => p.SortOrder)
            .ThenByDescending(p => p.CreatedAt)
            .Select(p => new ProjectListItemDto(
                p.Id,
                p.Title,
                p.Slug,
                p.ShortDescription,
                p.PriceFrom,
                p.ProductionDays,
                p.IsFeatured,
                p.Category.Name,
                p.Category.Slug,
                p.Category.Direction.Name,
                p.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()))
            .ToListAsync(ct);
    }
}