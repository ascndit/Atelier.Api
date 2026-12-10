using Atelier.Api.Abstraction;
using Atelier.Api.Features.Admin.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Atelier.Api.Controllers;

[Authorize(Roles = "superadmin")]
[ApiController]
[Route("api/admin/users")]
public sealed class AdminUsersController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Получить список администраторов и менеджеров (только superadmin)")]
    public async Task<ActionResult<IReadOnlyList<AdminUserDto>>> GetUsers(CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(new GetAdminUsersQuery(), ct);
        return Ok(result);
    }

    [HttpPost]
    [EndpointSummary("Создать новую учётную запись менеджера или администратора")]
    public async Task<IActionResult> CreateUser([FromBody] CreateAdminUserCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command, ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status201Created, new { id = result.EntityId });
    }

    [HttpPatch("{id:int}")]
    [EndpointSummary("Изменить роль или заблокировать/разблокировать сотрудника")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateAdminUserStatusCommand command, CancellationToken ct)
    {
        var result = await dispatcher.SendAsync(command with { Id = id }, ct);
        if (!result.Found)
            return NotFound(new { message = $"Сотрудник с ID {id} не найден." });
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return ValidationProblem(ModelState);
        }
        return NoContent();
    }
}