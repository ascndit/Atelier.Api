namespace Atelier.Api.Features.Catalog;

public record DirectionDto(
    int Id,
    string Name,
    string Slug,
    string? Description,
    string? ImageUrl,
    int CategoriesCount);

public record CategoryDto(
    int Id,
    int DirectionId,
    string Name,
    string Slug,
    string? Description,
    string? ImageUrl,
    int ProjectsCount);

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