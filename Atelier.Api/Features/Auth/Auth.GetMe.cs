using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Auth;

public record GetCurrentAdminQuery(int AdminId) : IRequest<AdminProfileDto?>;

public sealed class GetCurrentAdminHandler(AtelierDbContext db)
    : IRequestHandler<GetCurrentAdminQuery, AdminProfileDto?>
{
    public async Task<AdminProfileDto?> HandleAsync(
        GetCurrentAdminQuery request,
        CancellationToken ct = default)
    {
        return await db.Admins
            .AsNoTracking()
            .Where(a => a.Id == request.AdminId && a.IsActive)
            .Select(a => new AdminProfileDto(a.Id, a.Email, a.FullName, a.Role))
            .FirstOrDefaultAsync(ct);
    }
}