using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Catalog;

public record UpsertDirectionCommand : IRequest<AdminMutationResult>
{
    public int? Id { get; init; }

    [Required(ErrorMessage = "Укажите название направления.")]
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

public record DeleteDirectionCommand(int Id) : IRequest<AdminMutationResult>;

public sealed record AdminMutationResult(
    int? EntityId,
    bool Found,
    string? ErrorField,
    string? ErrorMessage)
{
    public bool IsSuccess => Found && ErrorMessage is null;

    public static AdminMutationResult NotFound() => new(null, false, null, null);
    public static AdminMutationResult Fail(string field, string message) => new(null, true, field, message);
    public static AdminMutationResult Ok(int? id = null) => new(id, true, null, null);
}

public sealed class UpsertDirectionHandler(AtelierDbContext db)
    : IRequestHandler<UpsertDirectionCommand, AdminMutationResult>
{
    public async Task<AdminMutationResult> HandleAsync(
        UpsertDirectionCommand request,
        CancellationToken ct = default)
    {
        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();

        var slugTaken = await db.Directions
            .AnyAsync(d => d.Slug == normalizedSlug && d.Id != request.Id, ct);

        if (slugTaken)
            return AdminMutationResult.Fail(nameof(request.Slug), $"Направление со slug '{normalizedSlug}' уже существует.");

        if (request.Id is null)
        {
            var entity = new Direction
            {
                Name = request.Name.Trim(),
                Slug = normalizedSlug,
                Description = request.Description?.Trim(),
                ImageUrl = request.ImageUrl?.Trim(),
                SortOrder = request.SortOrder,
                IsActive = request.IsActive
            };

            db.Directions.Add(entity);
            await db.SaveChangesAsync(ct);
            return AdminMutationResult.Ok(entity.Id);
        }

        var existing = await db.Directions.FirstOrDefaultAsync(d => d.Id == request.Id.Value, ct);
        if (existing is null)
            return AdminMutationResult.NotFound();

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

public sealed class DeleteDirectionHandler(AtelierDbContext db)
    : IRequestHandler<DeleteDirectionCommand, AdminMutationResult>
{
    public async Task<AdminMutationResult> HandleAsync(
        DeleteDirectionCommand request,
        CancellationToken ct = default)
    {
        var existing = await db.Directions
            .Include(d => d.Categories)
            .FirstOrDefaultAsync(d => d.Id == request.Id, ct);

        if (existing is null)
            return AdminMutationResult.NotFound();

        if (existing.Categories.Count > 0)
            return AdminMutationResult.Fail("Id", "Нельзя удалить направление, к которому привязаны категории.");

        db.Directions.Remove(existing);
        await db.SaveChangesAsync(ct);
        return AdminMutationResult.Ok();
    }
}