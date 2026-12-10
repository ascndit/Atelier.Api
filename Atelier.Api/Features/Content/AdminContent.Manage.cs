using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Content;

// --- Статьи ---
public record UpsertArticleCommand : IRequest<MutationResult>
{
    public int? Id { get; init; }
    public int? DirectionId { get; init; }
    public int? AuthorId { get; init; }

    [Required(ErrorMessage = "Укажите заголовок статьи.")]
    [MaxLength(250)]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите slug.")]
    [MaxLength(250)]
    public string Slug { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? Excerpt { get; init; }

    [Required(ErrorMessage = "Текст статьи не может быть пустым.")]
    public string Content { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? CoverImageUrl { get; init; }

    public bool IsPublished { get; init; }
    public DateTime? PublishedAt { get; init; }
}

public record DeleteArticleCommand(int Id) : IRequest<MutationResult>;

public sealed class UpsertArticleHandler(AtelierDbContext db)
    : IRequestHandler<UpsertArticleCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(UpsertArticleCommand request, CancellationToken ct = default)
    {
        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        if (await db.Articles.AnyAsync(a => a.Slug == normalizedSlug && a.Id != request.Id, ct))
            return MutationResult.Fail(nameof(request.Slug), $"Статья со slug '{normalizedSlug}' уже существует.");

        if (request.Id is null)
        {
            var entity = new Article
            {
                DirectionId = request.DirectionId,
                AuthorId = request.AuthorId,
                Title = request.Title.Trim(),
                Slug = normalizedSlug,
                Excerpt = request.Excerpt?.Trim(),
                Content = request.Content.Trim(),
                CoverImageUrl = request.CoverImageUrl?.Trim(),
                IsPublished = request.IsPublished,
                PublishedAt = request.IsPublished ? (request.PublishedAt ?? DateTime.UtcNow) : request.PublishedAt
            };
            db.Articles.Add(entity);
            await db.SaveChangesAsync(ct);
            return MutationResult.Ok(entity.Id);
        }

        var existing = await db.Articles.FirstOrDefaultAsync(a => a.Id == request.Id.Value, ct);
        if (existing is null)
            return MutationResult.NotFound();

        existing.DirectionId = request.DirectionId;
        existing.Title = request.Title.Trim();
        existing.Slug = normalizedSlug;
        existing.Excerpt = request.Excerpt?.Trim();
        existing.Content = request.Content.Trim();
        existing.CoverImageUrl = request.CoverImageUrl?.Trim();
        existing.IsPublished = request.IsPublished;
        existing.PublishedAt = request.IsPublished ? (request.PublishedAt ?? existing.PublishedAt ?? DateTime.UtcNow) : request.PublishedAt;

        await db.SaveChangesAsync(ct);
        return MutationResult.Ok(existing.Id);
    }
}

public sealed class DeleteArticleHandler(AtelierDbContext db)
    : IRequestHandler<DeleteArticleCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(DeleteArticleCommand request, CancellationToken ct = default)
    {
        var existing = await db.Articles.FirstOrDefaultAsync(a => a.Id == request.Id, ct);
        if (existing is null)
            return MutationResult.NotFound();

        db.Articles.Remove(existing);
        await db.SaveChangesAsync(ct);
        return MutationResult.Ok();
    }
}

// --- FAQ ---
public record UpsertFaqCommand : IRequest<MutationResult>
{
    public int? Id { get; init; }
    public int? DirectionId { get; init; }

    [Required(ErrorMessage = "Укажите вопрос.")]
    [MaxLength(500)]
    public string Question { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите ответ.")]
    public string Answer { get; init; } = string.Empty;

    public int SortOrder { get; init; }
    public bool IsPublished { get; init; } = true;
}

public record DeleteFaqCommand(int Id) : IRequest<MutationResult>;

public sealed class UpsertFaqHandler(AtelierDbContext db)
    : IRequestHandler<UpsertFaqCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(UpsertFaqCommand request, CancellationToken ct = default)
    {
        if (request.Id is null)
        {
            var entity = new Faq
            {
                DirectionId = request.DirectionId,
                Question = request.Question.Trim(),
                Answer = request.Answer.Trim(),
                SortOrder = request.SortOrder,
                IsPublished = request.IsPublished
            };
            db.Faqs.Add(entity);
            await db.SaveChangesAsync(ct);
            return MutationResult.Ok(entity.Id);
        }

        var existing = await db.Faqs.FirstOrDefaultAsync(f => f.Id == request.Id.Value, ct);
        if (existing is null)
            return MutationResult.NotFound();

        existing.DirectionId = request.DirectionId;
        existing.Question = request.Question.Trim();
        existing.Answer = request.Answer.Trim();
        existing.SortOrder = request.SortOrder;
        existing.IsPublished = request.IsPublished;

        await db.SaveChangesAsync(ct);
        return MutationResult.Ok(existing.Id);
    }
}

public sealed class DeleteFaqHandler(AtelierDbContext db)
    : IRequestHandler<DeleteFaqCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(DeleteFaqCommand request, CancellationToken ct = default)
    {
        var existing = await db.Faqs.FirstOrDefaultAsync(f => f.Id == request.Id, ct);
        if (existing is null)
            return MutationResult.NotFound();

        db.Faqs.Remove(existing);
        await db.SaveChangesAsync(ct);
        return MutationResult.Ok();
    }
}

// --- Контентные блоки ---
public record UpdateContentBlockCommand : IRequest<MutationResult>
{
    public int Id { get; init; }

    [MaxLength(200)]
    public string? Title { get; init; }

    [Required(ErrorMessage = "Содержимое блока обязательно.")]
    public string Content { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? ImageUrl { get; init; }

    public int SortOrder { get; init; }
    public bool IsActive { get; init; } = true;
}

public sealed class UpdateContentBlockHandler(AtelierDbContext db)
    : IRequestHandler<UpdateContentBlockCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(UpdateContentBlockCommand request, CancellationToken ct = default)
    {
        var existing = await db.ContentBlocks.FirstOrDefaultAsync(b => b.Id == request.Id, ct);
        if (existing is null)
            return MutationResult.NotFound();

        existing.Title = request.Title?.Trim();
        existing.Content = request.Content.Trim();
        existing.ImageUrl = request.ImageUrl?.Trim();
        existing.SortOrder = request.SortOrder;
        existing.IsActive = request.IsActive;

        await db.SaveChangesAsync(ct);
        return MutationResult.Ok(existing.Id);
    }
}

// --- Контакты и офисы ---
public record UpsertSiteContactCommand : IRequest<MutationResult>
{
    public int? Id { get; init; }

    [Required(ErrorMessage = "Укажите название офиса.")]
    [MaxLength(150)]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите телефон.")]
    [MaxLength(30)]
    public string Phone { get; init; } = string.Empty;

    [MaxLength(255)]
    [EmailAddress]
    public string? Email { get; init; }

    [Required(ErrorMessage = "Укажите адрес.")]
    [MaxLength(300)]
    public string Address { get; init; } = string.Empty;

    [MaxLength(200)]
    public string? WorkingHours { get; init; }

    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public Dictionary<string, string> SocialLinks { get; init; } = [];
    public bool IsPrimary { get; init; }
    public bool IsActive { get; init; } = true;
}

public record DeleteSiteContactCommand(int Id) : IRequest<MutationResult>;

public sealed class UpsertSiteContactHandler(AtelierDbContext db)
    : IRequestHandler<UpsertSiteContactCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(UpsertSiteContactCommand request, CancellationToken ct = default)
    {
        var serializedLinks = JsonSerializer.Serialize(request.SocialLinks);

        if (request.Id is null)
        {
            var entity = new SiteContact
            {
                Title = request.Title.Trim(),
                Phone = request.Phone.Trim(),
                Email = request.Email?.Trim(),
                Address = request.Address.Trim(),
                WorkingHours = request.WorkingHours?.Trim(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                SocialLinks = serializedLinks,
                IsPrimary = request.IsPrimary,
                IsActive = request.IsActive
            };
            db.SiteContacts.Add(entity);
            await db.SaveChangesAsync(ct);
            return MutationResult.Ok(entity.Id);
        }

        var existing = await db.SiteContacts.FirstOrDefaultAsync(c => c.Id == request.Id.Value, ct);
        if (existing is null)
            return MutationResult.NotFound();

        existing.Title = request.Title.Trim();
        existing.Phone = request.Phone.Trim();
        existing.Email = request.Email?.Trim();
        existing.Address = request.Address.Trim();
        existing.WorkingHours = request.WorkingHours?.Trim();
        existing.Latitude = request.Latitude;
        existing.Longitude = request.Longitude;
        existing.SocialLinks = serializedLinks;
        existing.IsPrimary = request.IsPrimary;
        existing.IsActive = request.IsActive;

        await db.SaveChangesAsync(ct);
        return MutationResult.Ok(existing.Id);
    }
}

public sealed class DeleteSiteContactHandler(AtelierDbContext db)
    : IRequestHandler<DeleteSiteContactCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(DeleteSiteContactCommand request, CancellationToken ct = default)
    {
        var existing = await db.SiteContacts.FirstOrDefaultAsync(c => c.Id == request.Id, ct);
        if (existing is null)
            return MutationResult.NotFound();

        db.SiteContacts.Remove(existing);
        await db.SaveChangesAsync(ct);
        return MutationResult.Ok();
    }
}