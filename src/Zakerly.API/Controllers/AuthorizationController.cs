using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zakerly.Application.Features.Authorization.PlatformRoles.AssignPlatformRole;
using Zakerly.Application.Features.Authorization.PlatformRoles.RemovePlatformRole;
using Zakerly.Application.Features.Authorization.PlatformRoles.GetUserPlatformRoles;
using Zakerly.Application.Features.Authorization.Permissions.AssignUserPermission;
using Zakerly.Application.Features.Authorization.Permissions.RemoveUserPermission;
using Zakerly.Application.Features.Authorization.Permissions.GetUserPermissions;
using Zakerly.Application.Features.Authorization.Users.ActivateUser;
using Zakerly.Application.Features.Authorization.Users.DeactivateUser;
using Zakerly.Application.Features.Authorization.Users.GetAllUsers;
using Zakerly.Application.Features.Authorization.Users.GetUserById;
using Zakerly.Application.Features.Authorization.AuditLogs.GetAuditLogs;

namespace Zakerly.API.Controllers;

[ApiController]
[Route("api/v1/authorization")]
[Authorize]
public class AuthorizationController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthorizationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    #region Platform Roles

    // POST: api/v1/authorization/platform-roles/assign
    [HttpPost("platform-roles/assign")]
    public async Task<IActionResult> AssignPlatformRole(
        [FromBody] AssignPlatformRoleCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // POST: api/v1/authorization/platform-roles/remove
    [HttpPost("platform-roles/remove")]
    public async Task<IActionResult> RemovePlatformRole(
        [FromBody] RemovePlatformRoleCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // GET: api/v1/authorization/platform-roles/{userId}
    [HttpGet("platform-roles/{userId:guid}")]
    public async Task<IActionResult> GetUserPlatformRoles(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserPlatformRolesQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region User Permissions

    // POST: api/v1/authorization/permissions/assign
    [HttpPost("permissions/assign")]
    public async Task<IActionResult> AssignUserPermission(
        [FromBody] AssignUserPermissionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // POST: api/v1/authorization/permissions/remove
    [HttpPost("permissions/remove")]
    public async Task<IActionResult> RemoveUserPermission(
        [FromBody] RemoveUserPermissionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // GET: api/v1/authorization/permissions/{userId}
    [HttpGet("permissions/{userId:guid}")]
    public async Task<IActionResult> GetUserPermissions(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserPermissionsQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion

    #region User Management

    // POST: api/v1/authorization/users/{userId}/activate
    [HttpPost("users/{userId:guid}/activate")]
    public async Task<IActionResult> ActivateUser(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new ActivateUserCommand(userId);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // POST: api/v1/authorization/users/{userId}/deactivate
    [HttpPost("users/{userId:guid}/deactivate")]
    public async Task<IActionResult> DeactivateUser(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateUserCommand(userId);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // GET: api/v1/authorization/users
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllUsersQuery(page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    // GET: api/v1/authorization/users/{userId}
    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> GetUserById(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(userId);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.User == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    #endregion

    #region Audit Logs

    // GET: api/v1/authorization/audit-logs
    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? actorUserId = null,
        [FromQuery] Guid? targetUserId = null,
        [FromQuery] string? action = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAuditLogsQuery(page, pageSize, actorUserId, targetUserId, action);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    #endregion
}