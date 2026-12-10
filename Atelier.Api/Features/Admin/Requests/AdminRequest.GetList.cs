using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Requests;

public record AdminCallbackRequestDto(
    int Id,
    string CustomerName,
    string Phone,
    string? Email,
    string? Comment,
    string? AdminNote,
    string? SourcePage,
    string StatusCode,
    string StatusName,
    int? DirectionId,
    string? DirectionName,
    int? ProjectId,
    string? ProjectTitle,
    int? AssignedAdminId,
    string? AssignedAdminName,
    DateTime CreatedAt);

public record GetAdminRequestsQuery(
    string? StatusCode,
    int? DirectionId,
    int? AssignedAdminId) : IRequest<IReadOnlyList<AdminCallbackRequestDto>>;

public sealed class GetAdminRequestsHandler(AtelierDbContext db)
    : IRequestHandler<GetAdminRequestsQuery, IReadOnlyList<AdminCallbackRequestDto>>
{
    public async Task<IReadOnlyList<AdminCallbackRequestDto>> HandleAsync(
        GetAdminRequestsQuery request,
        CancellationToken ct = default)
    {
        var query = db.CallbackRequests.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.StatusCode))
            query = query.Where(r => r.Status.Code == request.StatusCode);

        if (request.DirectionId.HasValue)
            query = query.Where(r => r.DirectionId == request.DirectionId.Value);

        if (request.AssignedAdminId.HasValue)
            query = query.Where(r => r.AssignedAdminId == request.AssignedAdminId.Value);

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new AdminCallbackRequestDto(
                r.Id,
                r.CustomerName,
                r.Phone,
                r.Email,
                r.Comment,
                r.AdminNote,
                r.SourcePage,
                r.Status.Code,
                r.Status.Name,
                r.DirectionId,
                r.Direction != null ? r.Direction.Name : null,
                r.ProjectId,
                r.Project != null ? r.Project.Title : null,
                r.AssignedAdminId,
                r.AssignedAdmin != null ? r.AssignedAdmin.FullName : null,
                r.CreatedAt))
            .ToListAsync(ct);
    }
}