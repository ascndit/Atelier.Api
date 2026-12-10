using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Catalog;

public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api")
            .WithTags("Catalog");
        
        group.MapGet("/directions", async (AtelierDbContext db, CancellationToken ct) =>
        {
            var directions = await db.Directions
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

            return Results.Ok(directions);
        })
        .WithSummary("Получить список активных направлений деятельности");
        
        group.MapGet("/directions/{slug}/categories", async (
            string slug,
            AtelierDbContext db,
            CancellationToken ct) =>
        {
            var directionExists = await db.Directions
                .AnyAsync(d => d.Slug == slug && d.IsActive, ct);

            if (!directionExists)
                return Results.NotFound(new { message = $"Направление '{slug}' не найдено." });

            var categories = await db.Categories
                .AsNoTracking()
                .Where(c => c.Direction.Slug == slug && c.IsActive)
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

            return Results.Ok(categories);
        })
        .WithSummary("Получить категории выбранного направления");
        
        group.MapGet("/projects", async (
            AtelierDbContext db,
            string? directionSlug,
            string? categorySlug,
            bool? featuredOnly,
            CancellationToken ct) =>
        {
            var query = db.Projects
                .AsNoTracking()
                .Where(p => p.IsActive && p.Category.IsActive && p.Category.Direction.IsActive);

            if (!string.IsNullOrWhiteSpace(directionSlug))
                query = query.Where(p => p.Category.Direction.Slug == directionSlug);

            if (!string.IsNullOrWhiteSpace(categorySlug))
                query = query.Where(p => p.Category.Slug == categorySlug);

            if (featuredOnly == true)
                query = query.Where(p => p.IsFeatured);

            var projects = await query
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

            return Results.Ok(projects);
        })
        .WithSummary("Получить список проектов каталога с опциональными фильтрами");
        
        group.MapGet("/projects/{slug}", async (
            string slug,
            AtelierDbContext db,
            CancellationToken ct) =>
        {
            var project = await db.Projects
                .AsNoTracking()
                .Where(p => p.Slug == slug && p.IsActive)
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

            return project is null
                ? Results.NotFound(new { message = $"Проект '{slug}' не найден." })
                : Results.Ok(project);
        })
        .WithSummary("Получить подробную карточку проекта с фото и характеристиками");

        return app;
    }
}