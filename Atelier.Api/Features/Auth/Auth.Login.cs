using System.ComponentModel.DataAnnotations;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Auth;

public record LoginCommand : IRequest<LoginResponseDto?>
{
    [Required(ErrorMessage = "Укажите email.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Укажите пароль.")]
    public string Password { get; init; } = string.Empty;
}

public record AdminProfileDto(
    int Id,
    string Email,
    string FullName,
    string Role);

public record LoginResponseDto(
    string AccessToken,
    DateTime ExpiresAt,
    AdminProfileDto Admin);

public sealed class LoginHandler(
    AtelierDbContext db,
    JwtTokenService jwtTokenService) : IRequestHandler<LoginCommand, LoginResponseDto?>
{
    public async Task<LoginResponseDto?> HandleAsync(
        LoginCommand request,
        CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var admin = await db.Admins
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Email.ToLower() == normalizedEmail && a.IsActive, ct);

        if (admin is null)
            return null;

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash);
        if (!isPasswordValid)
            return null;

        var (token, expiresAt) = jwtTokenService.GenerateToken(admin);

        return new LoginResponseDto(
            token,
            expiresAt,
            new AdminProfileDto(admin.Id, admin.Email, admin.FullName, admin.Role));
    }
}