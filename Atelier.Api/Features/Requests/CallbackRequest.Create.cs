using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Atelier.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Requests;

public record CreateCallbackRequestCommand : IRequest<CreateCallbackRequestResult>
{
    [Required(ErrorMessage = "Укажите ваше имя.")]
    [MaxLength(150, ErrorMessage = "Имя не должно превышать 150 символов.")]
    public string CustomerName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите номер телефона.")]
    [MaxLength(30, ErrorMessage = "Телефон не должен превышать 30 символов.")]
    [RegularExpression(@"^\+?[0-9\s\-\(\)]{7,25}$", ErrorMessage = "Некорректный формат номера телефона.")]
    public string Phone { get; init; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Email не должен превышать 255 символов.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    public string? Email { get; init; }

    [MaxLength(2000, ErrorMessage = "Комментарий не должен превышать 2000 символов.")]
    public string? Comment { get; init; }

    public int? DirectionId { get; init; }
    public int? ProjectId { get; init; }

    [MaxLength(255, ErrorMessage = "URL страницы не должен превышать 255 символов.")]
    public string? SourcePage { get; init; }
}

public record CreatedCallbackRequestDto(
    int Id,
    string CustomerName,
    string Phone,
    string StatusCode,
    string StatusName,
    DateTime CreatedAt);

public sealed record CreateCallbackRequestResult(
    CreatedCallbackRequestDto? Data,
    string? ErrorField,
    string? ErrorMessage)
{
    public bool IsSuccess => Data is not null;

    public static CreateCallbackRequestResult Ok(CreatedCallbackRequestDto data) =>
        new(data, null, null);

    public static CreateCallbackRequestResult Fail(string field, string message) =>
        new(null, field, message);
}

public sealed class CreateCallbackRequestHandler(AtelierDbContext db)
    : IRequestHandler<CreateCallbackRequestCommand, CreateCallbackRequestResult>
{
    public async Task<CreateCallbackRequestResult> HandleAsync(
        CreateCallbackRequestCommand request,
        CancellationToken ct = default)
    {
        var initialStatus = await db.RequestStatuses
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code == "new", ct)
            ?? throw new InvalidOperationException("В таблице request_statuses отсутствует базовый статус 'new'.");

        var resolvedDirectionId = request.DirectionId;

        if (request.ProjectId.HasValue)
        {
            var projectInfo = await db.Projects
                .AsNoTracking()
                .Where(p => p.Id == request.ProjectId.Value && p.IsActive)
                .Select(p => new { p.Id, p.Category.DirectionId })
                .FirstOrDefaultAsync(ct);

            if (projectInfo is null)
                return CreateCallbackRequestResult.Fail(nameof(request.ProjectId), "Указанный проект не найден или неактивен.");

            // Если клиент оставил заявку со страницы проекта и directionId не передан явно — подставляем его автоматически
            resolvedDirectionId ??= projectInfo.DirectionId;
        }

        if (resolvedDirectionId.HasValue)
        {
            var directionExists = await db.Directions
                .AnyAsync(d => d.Id == resolvedDirectionId.Value && d.IsActive, ct);

            if (!directionExists)
                return CreateCallbackRequestResult.Fail(nameof(request.DirectionId), "Указанное направление не найдено или неактивно.");
        }

        var entity = new CallbackRequest
        {
            StatusId = initialStatus.Id,
            DirectionId = resolvedDirectionId,
            ProjectId = request.ProjectId,
            CustomerName = request.CustomerName.Trim(),
            Phone = request.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim(),
            SourcePage = string.IsNullOrWhiteSpace(request.SourcePage) ? null : request.SourcePage.Trim()
        };

        db.CallbackRequests.Add(entity);
        await db.SaveChangesAsync(ct);

        return CreateCallbackRequestResult.Ok(new CreatedCallbackRequestDto(
            entity.Id,
            entity.CustomerName,
            entity.Phone,
            initialStatus.Code,
            initialStatus.Name,
            entity.CreatedAt));
    }
}