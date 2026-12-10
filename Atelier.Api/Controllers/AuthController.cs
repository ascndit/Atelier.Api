using System.Security.Claims;
using Atelier.Api.Abstraction;
using Atelier.Api.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IDispatcher dispatcher) : ControllerBase
{
    [HttpPost("login")]
    [EndpointSummary("Вход администратора и получение JWT-токена")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginCommand command,
        CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command, ct);

        if (result is null)
            return Unauthorized(new { message = "Неверный email или пароль." });

        return Ok(result);
    }

    [Authorize]
    [HttpGet("me")]
    [EndpointSummary("Получить профиль текущего авторизованного администратора")]
    [ProducesResponseType(typeof(AdminProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AdminProfileDto>> GetMe(CancellationToken ct)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var adminId))
            return Unauthorized();

        var profile = await dispatcher.SendAsync(new GetCurrentAdminQuery(adminId), ct);

        if (profile is null)
            return Unauthorized();

        return Ok(profile);
    }
}