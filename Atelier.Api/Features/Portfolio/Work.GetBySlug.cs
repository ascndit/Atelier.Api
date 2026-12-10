using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Portfolio;

public record WorkImageDto(
    int Id,
    string ImageUrl,
    string? AltText,
    bool IsMain,
    int SortOrder);

public record WorkDetailsDto(
    int Id,
    string Title,
    string Slug,
    string? Description,
    string? ClientReview,
    string? Location,
    DateOnly? CompletedDate,
    string DirectionName,
    string DirectionSlug,
    string? ProjectTitle,
    string? ProjectSlug,
    IReadOnlyList<WorkImageDto> Images);

public record GetWorkBySlugQuery(string Slug) : IRequest<WorkDetailsDto?>;

public sealed class GetWorkBySlugHandler(AtelierDbContext db)
    : IRequestHandler<GetWorkBySlugQuery, WorkDetailsDto?>
{
    public async Task<WorkDetailsDto?> HandleAsync(
        GetWorkBySlugQuery request,
        CancellationToken ct = default)
    {
        return await db.Works
            .AsNoTracking()
            .Where(w => w.Slug == request.Slug && w.IsPublished)
            .Select(w => new WorkDetailsDto(
                w.Id,
                w.Title,
                w.Slug,
                w.Description,
                w.ClientReview,
                w.Location,
                w.CompletedDate,
                w.Direction.Name,
                w.Direction.Slug,
                w.Project != null ? w.Project.Title : null,
                w.Project != null ? w.Project.Slug : null,
                w.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => new WorkImageDto(i.Id, i.ImageUrl, i.AltText, i.IsMain, i.SortOrder))
                    .ToList()))
            .FirstOrDefaultAsync(ct);
    }
}