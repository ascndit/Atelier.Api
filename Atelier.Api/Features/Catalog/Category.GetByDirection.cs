using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Catalog;

public record CategoryDto(
    int Id,
    int DirectionId,
    string Name,
    string Slug,
    string? Description,
    string? ImageUrl,
    int ProjectsCount);

public record GetCategoriesByDirectionQuery(string DirectionSlug)
    : IRequest<IReadOnlyList<CategoryDto>?>;

public sealed class GetCategoriesByDirectionHandler(AtelierDbContext db)
    : IRequestHandler<GetCategoriesByDirectionQuery, IReadOnlyList<CategoryDto>?>
{
    public async Task<IReadOnlyList<CategoryDto>?> HandleAsync(
        GetCategoriesByDirectionQuery request,
        CancellationToken ct = default)
    {
        var directionExists = await db.Directions
            .AnyAsync(d => d.Slug == request.DirectionSlug && d.IsActive, ct);

        if (!directionExists)
            return null;

        return await db.Categories
            .AsNoTracking()
            .Where(c => c.Direction.Slug == request.DirectionSlug && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .Select(c => new CategoryDto(
                c.Id,
                c.DirectionId,
                c.Name,
                c.Slug,
                c.Description,
                c.ImageUrl,
                c.Projects.Count(p => p.IsActive)))
            .ToListAsync(ct);
    }
}