using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Admin.Requests;

public record RequestStatusDto(
    int Id,
    string Code,
    string Name);

public record GetRequestStatusesQuery : IRequest<IReadOnlyList<RequestStatusDto>>;

public sealed class GetRequestStatusesHandler(AtelierDbContext db)
    : IRequestHandler<GetRequestStatusesQuery, IReadOnlyList<RequestStatusDto>>
{
    public async Task<IReadOnlyList<RequestStatusDto>> HandleAsync(
        GetRequestStatusesQuery request,
        CancellationToken ct = default)
    {
        return await db.RequestStatuses
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .Select(s => new RequestStatusDto(s.Id, s.Code, s.Name))
            .ToListAsync(ct);
    }
}