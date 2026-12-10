using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Catalog;

public record ProjectImageDto(
    int Id,
    string ImageUrl,
    string? AltText,
    bool IsMain,
    int SortOrder);

public record ProjectCharacteristicDto(
    string Name,
    string Value,
    string? Unit);

public record ProjectDetailsDto(
    int Id,
    string Title,
    string Slug,
    string? ShortDescription,
    string? Description,
    decimal? PriceFrom,
    int? ProductionDays,
    bool IsFeatured,
    string CategoryName,
    string CategorySlug,
    string DirectionName,
    string DirectionSlug,
    IReadOnlyList<ProjectImageDto> Images,
    IReadOnlyList<ProjectCharacteristicDto> Characteristics);

public record GetProjectBySlugQuery(string Slug) : IRequest<ProjectDetailsDto?>;

public sealed class GetProjectBySlugHandler(AtelierDbContext db)
    : IRequestHandler<GetProjectBySlugQuery, ProjectDetailsDto?>
{
    public async Task<ProjectDetailsDto?> HandleAsync(
        GetProjectBySlugQuery request,
        CancellationToken ct = default)
    {
        return await db.Projects
            .AsNoTracking()
            .Where(p => p.Slug == request.Slug && p.IsActive)
            .Select(p => new ProjectDetailsDto(
                p.Id,
                p.Title,
                p.Slug,
                p.ShortDescription,
                p.Description,
                p.PriceFrom,
                p.ProductionDays,
                p.IsFeatured,
                p.Category.Name,
                p.Category.Slug,
                p.Category.Direction.Name,
                p.Category.Direction.Slug,
                p.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => new ProjectImageDto(i.Id, i.ImageUrl, i.AltText, i.IsMain, i.SortOrder))
                    .ToList(),
                p.Characteristics
                    .OrderBy(ch => ch.CharacteristicType.SortOrder)
                    .Select(ch => new ProjectCharacteristicDto(
                        ch.CharacteristicType.Name,
                        ch.Value,
                        ch.CharacteristicType.Unit))
                    .ToList()))
            .FirstOrDefaultAsync(ct);
    }
}