using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Catalog;

public record UpsertCategoryCommand : IRequest<AdminMutationResult>
{
    public int? Id { get; init; }

    [Required(ErrorMessage = "Укажите ID направления.")]
    public int DirectionId { get; init; }

    [Required(ErrorMessage = "Укажите название категории.")]
    [MaxLength(150)]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите slug.")]
    [MaxLength(150)]
    public string Slug { get; init; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; init; }

    [MaxLength(500)]
    public string? ImageUrl { get; init; }

    public int SortOrder { get; init; }
    public bool IsActive { get; init; } = true;
}

public record DeleteCategoryCommand(int Id) : IRequest<AdminMutationResult>;

public sealed class UpsertCategoryHandler(AtelierDbContext db)
    : IRequestHandler<UpsertCategoryCommand, AdminMutationResult>
{
    public async Task<AdminMutationResult> HandleAsync(
        UpsertCategoryCommand request,
        CancellationToken ct = default)
    {
        var directionExists = await db.Directions.AnyAsync(d => d.Id == request.DirectionId, ct);
        if (!directionExists)
            return AdminMutationResult.Fail(nameof(request.DirectionId), "Указанное направление не найдено.");

        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        var slugTaken = await db.Categories
            .AnyAsync(c => c.Slug == normalizedSlug && c.Id != request.Id, ct);

        if (slugTaken)
            return AdminMutationResult.Fail(nameof(request.Slug), $"Категория со slug '{normalizedSlug}' уже существует.");

        if (request.Id is null)
        {
            var entity = new Category
            {
                DirectionId = request.DirectionId,
                Name = request.Name.Trim(),
                Slug = normalizedSlug,
                Description = request.Description?.Trim(),
                ImageUrl = request.ImageUrl?.Trim(),
                SortOrder = request.SortOrder,
                IsActive = request.IsActive
            };

            db.Categories.Add(entity);
            await db.SaveChangesAsync(ct);
            return AdminMutationResult.Ok(entity.Id);
        }

        var existing = await db.Categories.FirstOrDefaultAsync(c => c.Id == request.Id.Value, ct);
        if (existing is null)
            return AdminMutationResult.NotFound();

        existing.DirectionId = request.DirectionId;
        existing.Name = request.Name.Trim();
        existing.Slug = normalizedSlug;
        existing.Description = request.Description?.Trim();
        existing.ImageUrl = request.ImageUrl?.Trim();
        existing.SortOrder = request.SortOrder;
        existing.IsActive = request.IsActive;

        await db.SaveChangesAsync(ct);
        return AdminMutationResult.Ok(existing.Id);
    }
}

public sealed class DeleteCategoryHandler(AtelierDbContext db)
    : IRequestHandler<DeleteCategoryCommand, AdminMutationResult>
{
    public async Task<AdminMutationResult> HandleAsync(
        DeleteCategoryCommand request,
        CancellationToken ct = default)
    {
        var existing = await db.Categories
            .Include(c => c.Projects)
            .FirstOrDefaultAsync(c => c.Id == request.Id, ct);

        if (existing is null)
            return AdminMutationResult.NotFound();

        if (existing.Projects.Count > 0)
            return AdminMutationResult.Fail("Id", "Нельзя удалить категорию, в которой есть проекты.");

        db.Categories.Remove(existing);
        await db.SaveChangesAsync(ct);
        return AdminMutationResult.Ok();
    }
}