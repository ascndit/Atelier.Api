using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Portfolio;

public record UpsertWorkImageInput(
    string ImageUrl,
    string? AltText,
    bool IsMain,
    int SortOrder);

public record UpsertWorkCommand : IRequest<MutationResult>
{
    public int? Id { get; init; }

    [Required(ErrorMessage = "Укажите ID направления.")]
    public int DirectionId { get; init; }

    public int? ProjectId { get; init; }

    [Required(ErrorMessage = "Укажите заголовок работы.")]
    [MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите slug.")]
    [MaxLength(200)]
    public string Slug { get; init; } = string.Empty;

    public string? Description { get; init; }
    public string? ClientReview { get; init; }

    [MaxLength(200)]
    public string? Location { get; init; }

    public DateOnly? CompletedDate { get; init; }
    public bool IsPublished { get; init; } = true;

    public List<UpsertWorkImageInput> Images { get; init; } = [];
}

public record DeleteWorkCommand(int Id) : IRequest<MutationResult>;

public sealed class UpsertWorkHandler(AtelierDbContext db)
    : IRequestHandler<UpsertWorkCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(
        UpsertWorkCommand request,
        CancellationToken ct = default)
    {
        var directionExists = await db.Directions.AnyAsync(d => d.Id == request.DirectionId, ct);
        if (!directionExists)
            return MutationResult.Fail(nameof(request.DirectionId), "Указанное направление не найдено.");

        if (request.ProjectId.HasValue)
        {
            var projectExists = await db.Projects.AnyAsync(p => p.Id == request.ProjectId.Value, ct);
            if (!projectExists)
                return MutationResult.Fail(nameof(request.ProjectId), "Указанный типовой проект не найден.");
        }

        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        var slugTaken = await db.Works.AnyAsync(w => w.Slug == normalizedSlug && w.Id != request.Id, ct);
        if (slugTaken)
            return MutationResult.Fail(nameof(request.Slug), $"Работа со slug '{normalizedSlug}' уже существует.");

        if (request.Id is null)
        {
            var entity = new Work
            {
                DirectionId = request.DirectionId,
                ProjectId = request.ProjectId,
                Title = request.Title.Trim(),
                Slug = normalizedSlug,
                Description = request.Description?.Trim(),
                ClientReview = request.ClientReview?.Trim(),
                Location = request.Location?.Trim(),
                CompletedDate = request.CompletedDate,
                IsPublished = request.IsPublished,
                Images = request.Images.Select(i => new WorkImage
                {
                    ImageUrl = i.ImageUrl.Trim(),
                    AltText = i.AltText?.Trim(),
                    IsMain = i.IsMain,
                    SortOrder = i.SortOrder
                }).ToList()
            };

            db.Works.Add(entity);
            await db.SaveChangesAsync(ct);
            return MutationResult.Ok(entity.Id);
        }

        var existing = await db.Works
            .Include(w => w.Images)
            .FirstOrDefaultAsync(w => w.Id == request.Id.Value, ct);

        if (existing is null)
            return MutationResult.NotFound();

        existing.DirectionId = request.DirectionId;
        existing.ProjectId = request.ProjectId;
        existing.Title = request.Title.Trim();
        existing.Slug = normalizedSlug;
        existing.Description = request.Description?.Trim();
        existing.ClientReview = request.ClientReview?.Trim();
        existing.Location = request.Location?.Trim();
        existing.CompletedDate = request.CompletedDate;
        existing.IsPublished = request.IsPublished;

        db.WorkImages.RemoveRange(existing.Images);
        existing.Images = request.Images.Select(i => new WorkImage
        {
            ImageUrl = i.ImageUrl.Trim(),
            AltText = i.AltText?.Trim(),
            IsMain = i.IsMain,
            SortOrder = i.SortOrder
        }).ToList();

        await db.SaveChangesAsync(ct);
        return MutationResult.Ok(existing.Id);
    }
}

public sealed class DeleteWorkHandler(AtelierDbContext db)
    : IRequestHandler<DeleteWorkCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(
        DeleteWorkCommand request,
        CancellationToken ct = default)
    {
        var existing = await db.Works.FirstOrDefaultAsync(w => w.Id == request.Id, ct);
        if (existing is null)
            return MutationResult.NotFound();

        db.Works.Remove(existing);
        await db.SaveChangesAsync(ct);
        return MutationResult.Ok();
    }
}