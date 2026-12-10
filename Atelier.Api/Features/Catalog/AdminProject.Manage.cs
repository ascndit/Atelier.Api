using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Catalog;

public record UpsertProjectImageInput(
    string ImageUrl,
    string? AltText,
    bool IsMain,
    int SortOrder);

public record UpsertProjectCharacteristicInput(
    int CharacteristicTypeId,
    string Value);

public record UpsertProjectCommand : IRequest<AdminMutationResult>
{
    public int? Id { get; init; }

    [Required(ErrorMessage = "Укажите ID категории.")]
    public int CategoryId { get; init; }

    [Required(ErrorMessage = "Укажите название проекта.")]
    [MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите slug.")]
    [MaxLength(200)]
    public string Slug { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? ShortDescription { get; init; }

    public string? Description { get; init; }
    public decimal? PriceFrom { get; init; }
    public int? ProductionDays { get; init; }
    public bool IsFeatured { get; init; }
    public bool IsActive { get; init; } = true;
    public int SortOrder { get; init; }

    public List<UpsertProjectImageInput> Images { get; init; } = [];
    public List<UpsertProjectCharacteristicInput> Characteristics { get; init; } = [];
}

public record DeleteProjectCommand(int Id) : IRequest<AdminMutationResult>;

public sealed class UpsertProjectHandler(AtelierDbContext db)
    : IRequestHandler<UpsertProjectCommand, AdminMutationResult>
{
    public async Task<AdminMutationResult> HandleAsync(
        UpsertProjectCommand request,
        CancellationToken ct = default)
    {
        var categoryExists = await db.Categories.AnyAsync(c => c.Id == request.CategoryId, ct);
        if (!categoryExists)
            return AdminMutationResult.Fail(nameof(request.CategoryId), "Указанная категория не найдена.");

        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        var slugTaken = await db.Projects
            .AnyAsync(p => p.Slug == normalizedSlug && p.Id != request.Id, ct);

        if (slugTaken)
            return AdminMutationResult.Fail(nameof(request.Slug), $"Проект со slug '{normalizedSlug}' уже существует.");

        if (request.Characteristics.Count > 0)
        {
            var requestedTypeIds = request.Characteristics.Select(c => c.CharacteristicTypeId).Distinct().ToList();
            var existingCount = await db.CharacteristicTypes
                .CountAsync(t => requestedTypeIds.Contains(t.Id), ct);

            if (existingCount != requestedTypeIds.Count)
                return AdminMutationResult.Fail(nameof(request.Characteristics), "Один или несколько типов характеристик не найдены.");
        }

        if (request.Id is null)
        {
            var entity = new Project
            {
                CategoryId = request.CategoryId,
                Title = request.Title.Trim(),
                Slug = normalizedSlug,
                ShortDescription = request.ShortDescription?.Trim(),
                Description = request.Description?.Trim(),
                PriceFrom = request.PriceFrom,
                ProductionDays = request.ProductionDays,
                IsFeatured = request.IsFeatured,
                IsActive = request.IsActive,
                SortOrder = request.SortOrder,
                Images = request.Images.Select(i => new ProjectImage
                {
                    ImageUrl = i.ImageUrl.Trim(),
                    AltText = i.AltText?.Trim(),
                    IsMain = i.IsMain,
                    SortOrder = i.SortOrder
                }).ToList(),
                Characteristics = request.Characteristics.Select(c => new ProjectCharacteristic
                {
                    CharacteristicTypeId = c.CharacteristicTypeId,
                    Value = c.Value.Trim()
                }).ToList()
            };

            db.Projects.Add(entity);
            await db.SaveChangesAsync(ct);
            return AdminMutationResult.Ok(entity.Id);
        }

        var existing = await db.Projects
            .Include(p => p.Images)
            .Include(p => p.Characteristics)
            .FirstOrDefaultAsync(p => p.Id == request.Id.Value, ct);

        if (existing is null)
            return AdminMutationResult.NotFound();

        existing.CategoryId = request.CategoryId;
        existing.Title = request.Title.Trim();
        existing.Slug = normalizedSlug;
        existing.ShortDescription = request.ShortDescription?.Trim();
        existing.Description = request.Description?.Trim();
        existing.PriceFrom = request.PriceFrom;
        existing.ProductionDays = request.ProductionDays;
        existing.IsFeatured = request.IsFeatured;
        existing.IsActive = request.IsActive;
        existing.SortOrder = request.SortOrder;

        db.ProjectImages.RemoveRange(existing.Images);
        existing.Images = request.Images.Select(i => new ProjectImage
        {
            ImageUrl = i.ImageUrl.Trim(),
            AltText = i.AltText?.Trim(),
            IsMain = i.IsMain,
            SortOrder = i.SortOrder
        }).ToList();

        db.ProjectCharacteristics.RemoveRange(existing.Characteristics);
        existing.Characteristics = request.Characteristics.Select(c => new ProjectCharacteristic
        {
            CharacteristicTypeId = c.CharacteristicTypeId,
            Value = c.Value.Trim()
        }).ToList();

        await db.SaveChangesAsync(ct);
        return AdminMutationResult.Ok(existing.Id);
    }
}

public sealed class DeleteProjectHandler(AtelierDbContext db)
    : IRequestHandler<DeleteProjectCommand, AdminMutationResult>
{
    public async Task<AdminMutationResult> HandleAsync(
        DeleteProjectCommand request,
        CancellationToken ct = default)
    {
        var existing = await db.Projects.FirstOrDefaultAsync(p => p.Id == request.Id, ct);
        if (existing is null)
            return AdminMutationResult.NotFound();

        db.Projects.Remove(existing);
        await db.SaveChangesAsync(ct);
        return AdminMutationResult.Ok();
    }
}