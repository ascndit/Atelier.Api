using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Catalog;

public record DirectionDto(
    int Id,
    string Name,
    string Slug,
    string? Description,
    string? ImageUrl,
    int CategoriesCount);

public record GetAllDirectionsQuery : IRequest<IReadOnlyList<DirectionDto>>;

public sealed class GetAllDirectionsHandler(AtelierDbContext db)
    : IRequestHandler<GetAllDirectionsQuery, IReadOnlyList<DirectionDto>>
{
    public async Task<IReadOnlyList<DirectionDto>> HandleAsync(
        GetAllDirectionsQuery request,
        CancellationToken ct = default)
    {
        return await db.Directions
            .AsNoTracking()
            .Where(d => d.IsActive)
            .OrderBy(d => d.SortOrder)
            .Select(d => new DirectionDto(
                d.Id,
                d.Name,
                d.Slug,
                d.Description,
                d.ImageUrl,
                d.Categories.Count(c => c.IsActive)))
            .ToListAsync(ct);
    }
}