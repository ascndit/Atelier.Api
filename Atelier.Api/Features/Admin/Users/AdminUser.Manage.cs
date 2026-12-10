using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;
using AdminEntity = Atelier.Api.Data.Entities.Admin;

namespace Atelier.Api.Features.Admin.Users;

public record AdminUserDto(
    int Id,
    string Email,
    string FullName,
    string Role,
    bool IsActive,
    DateTime CreatedAt);

public record GetAdminUsersQuery : IRequest<IReadOnlyList<AdminUserDto>>;

public record CreateAdminUserCommand : IRequest<MutationResult>
{
    [Required(ErrorMessage = "Укажите email.")]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите пароль.")]
    [MinLength(8, ErrorMessage = "Пароль должен содержать минимум 8 символов.")]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите ФИО сотрудника.")]
    [MaxLength(150)]
    public string FullName { get; init; } = string.Empty;

    [Required]
    [RegularExpression("^(superadmin|manager)$", ErrorMessage = "Допустимые роли: superadmin или manager.")]
    public string Role { get; init; } = "manager";
}

public record UpdateAdminUserStatusCommand(int Id, bool IsActive, string Role) : IRequest<MutationResult>;

public sealed class GetAdminUsersHandler(AtelierDbContext db)
    : IRequestHandler<GetAdminUsersQuery, IReadOnlyList<AdminUserDto>>
{
    public async Task<IReadOnlyList<AdminUserDto>> HandleAsync(GetAdminUsersQuery request, CancellationToken ct = default)
    {
        return await db.Admins
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => new AdminUserDto(a.Id, a.Email, a.FullName, a.Role, a.IsActive, a.CreatedAt))
            .ToListAsync(ct);
    }
}

public sealed class CreateAdminUserHandler(AtelierDbContext db)
    : IRequestHandler<CreateAdminUserCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(CreateAdminUserCommand request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await db.Admins.AnyAsync(a => a.Email.ToLower() == normalizedEmail, ct))
            return MutationResult.Fail(nameof(request.Email), "Сотрудник с таким email уже существует.");

        var entity = new AdminEntity
        {
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName.Trim(),
            Role = request.Role,
            IsActive = true
        };

        db.Admins.Add(entity);
        await db.SaveChangesAsync(ct);
        return MutationResult.Ok(entity.Id);
    }
}

public sealed class UpdateAdminUserStatusHandler(AtelierDbContext db)
    : IRequestHandler<UpdateAdminUserStatusCommand, MutationResult>
{
    public async Task<MutationResult> HandleAsync(UpdateAdminUserStatusCommand request, CancellationToken ct = default)
    {
        if (request.Role is not ("superadmin" or "manager"))
            return MutationResult.Fail(nameof(request.Role), "Допустимые роли: superadmin или manager.");

        var existing = await db.Admins.FirstOrDefaultAsync(a => a.Id == request.Id, ct);
        if (existing is null)
            return MutationResult.NotFound();

        existing.IsActive = request.IsActive;
        existing.Role = request.Role;

        await db.SaveChangesAsync(ct);
        return MutationResult.Ok(existing.Id);
    }
}