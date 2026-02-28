using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletPlatform.IdentityService.Application.Handlers.Commands.UpdateCurrentUser;
using WalletPlatform.IdentityService.Application.Handlers.Queries.GetCurrentUserContactData;
using WalletPlatform.IdentityService.Application.Handlers.Queries.GetCurrentUserRole;
using WalletPlatform.IdentityService.Contracts.Users;
using WalletPlatform.Shared.Contracts.Authorization;

namespace WalletPlatform.IdentityService.Host.Controllers;

/// <summary>
/// API пользователей: получение по Id (Manager), контактные данные (ФИО + email).
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/users")]
[Authorize]
[Produces("application/json")]
public sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAuthorizationData _authorizationData;

    public UsersController(IMediator mediator, IAuthorizationData authorizationData)
    {
        _mediator = mediator;
        _authorizationData = authorizationData;
    }

    /// <summary>
    /// Возвращает контактные данные текущего пользователя (результат кешируется по userId).
    /// </summary>
    [HttpGet("current/contact-data")]
    [ProducesResponseType(typeof(UserContactDataResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUserContactData(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCurrentUserContactDataQuery(_authorizationData.UserId), cancellationToken);
        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Обновляет данные текущего пользователя (профиль: ФИО, email, никнейм, дата рождения, пол, подписка).
    /// </summary>
    [HttpPut("current")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCurrentUser(
        [FromBody] UpdateCurrentUserRequest request,
        CancellationToken cancellationToken)
    {
        bool success = await _mediator.Send(new UpdateCurrentUserCommand(request), cancellationToken);
        if (!success)
        {
            return NotFound();
        }
        return Ok();
    }

    /// <summary>
    /// Возвращает роль текущего пользователя (данные из IAuthorizationData). Request пустой.
    /// </summary>
    [HttpGet("current/role")]
    [ProducesResponseType(typeof(CurrentUserRoleResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrentUserRole(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCurrentUserRoleQuery(), cancellationToken);
        return Ok(result);
    }
}
