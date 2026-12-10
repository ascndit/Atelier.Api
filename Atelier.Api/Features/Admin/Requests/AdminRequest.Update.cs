using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Requests;

public record UpdateCallbackRequestCommand : IRequest<UpdateCallbackRequestResult>
{
    public int Id { get; init; }

    [Required(ErrorMessage = "Укажите код статуса.")]
    [MaxLength(50)]
    public string StatusCode { get; init; } = string.Empty;

    public int? AssignedAdminId { get; init; }

    [MaxLength(2000, ErrorMessage = "Заметка не должна превышать 2000 символов.")]
    public string? AdminNote { get; init; }
}

public sealed record UpdateCallbackRequestResult(
    bool Found,
    string? ErrorField,
    string? ErrorMessage)
{
    public bool IsSuccess => Found && ErrorMessage is null;

    public static UpdateCallbackRequestResult NotFound() => new(false, null, null);
    public static UpdateCallbackRequestResult Fail(string field, string message) => new(true, field, message);
    public static UpdateCallbackRequestResult Ok() => new(true, null, null);
}

public sealed class UpdateCallbackRequestHandler(AtelierDbContext db)
    : IRequestHandler<UpdateCallbackRequestCommand, UpdateCallbackRequestResult>
{
    public async Task<UpdateCallbackRequestResult> HandleAsync(
        UpdateCallbackRequestCommand request,
        CancellationToken ct = default)
    {
        var entity = await db.CallbackRequests
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (entity is null)
            return UpdateCallbackRequestResult.NotFound();

        var status = await db.RequestStatuses
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Code == request.StatusCode.Trim(), ct);

        if (status is null)
            return UpdateCallbackRequestResult.Fail(nameof(request.StatusCode), $"Статус '{request.StatusCode}' не найден.");

        if (request.AssignedAdminId.HasValue)
        {
            var adminExists = await db.Admins
                .AnyAsync(a => a.Id == request.AssignedAdminId.Value && a.IsActive, ct);

            if (!adminExists)
                return UpdateCallbackRequestResult.Fail(nameof(request.AssignedAdminId), "Указанный администратор не найден или неактивен.");
        }

        entity.StatusId = status.Id;
        entity.AssignedAdminId = request.AssignedAdminId;
        entity.AdminNote = string.IsNullOrWhiteSpace(request.AdminNote) ? null : request.AdminNote.Trim();

        await db.SaveChangesAsync(ct);
        return UpdateCallbackRequestResult.Ok();
    }
}