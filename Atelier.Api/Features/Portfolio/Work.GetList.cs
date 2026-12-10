using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Portfolio;

public record WorkListItemDto(
    int Id,
    string Title,
    string Slug,
    string? Location,
    DateOnly? CompletedDate,
    string DirectionName,
    string DirectionSlug,
    string? ProjectTitle,
    string? ProjectSlug,
    string? MainImageUrl);

public record GetWorksQuery(string? DirectionSlug) : IRequest<IReadOnlyList<WorkListItemDto>>;

public sealed class GetWorksHandler(AtelierDbContext db)
    : IRequestHandler<GetWorksQuery, IReadOnlyList<WorkListItemDto>>
{
    public async Task<IReadOnlyList<WorkListItemDto>> HandleAsync(
        GetWorksQuery request,
        CancellationToken ct = default)
    {
        var query = db.Works
            .AsNoTracking()
            .Where(w => w.IsPublished && w.Direction.IsActive);

        if (!string.IsNullOrWhiteSpace(request.DirectionSlug))
            query = query.Where(w => w.Direction.Slug == request.DirectionSlug);

        return await query
            .OrderByDescending(w => w.CompletedDate)
            .ThenByDescending(w => w.CreatedAt)
            .Select(w => new WorkListItemDto(
                w.Id,
                w.Title,
                w.Slug,
                w.Location,
                w.CompletedDate,
                w.Direction.Name,
                w.Direction.Slug,
                w.Project != null ? w.Project.Title : null,
                w.Project != null ? w.Project.Slug : null,
                w.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()))
            .ToListAsync(ct);
    }
}