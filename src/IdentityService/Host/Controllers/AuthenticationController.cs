using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.IdentityService.Application.Handlers.Commands.ConfirmEmail;
using WalletPlatform.IdentityService.Application.Handlers.Commands.LoginByEmailPassword;
using WalletPlatform.IdentityService.Application.Handlers.Commands.RegisterByEmailPassword;
using WalletPlatform.IdentityService.Application.Handlers.Queries.RefreshToken;
using WalletPlatform.IdentityService.Application.Handlers.Queries.ValidateToken;
using WalletPlatform.IdentityService.Contracts.Authentication;
using WalletPlatform.Shared.Contracts.Utilities.Helpers;

namespace WalletPlatform.IdentityService.Host.Controllers;

/// <summary>
/// API аутентификации (регистрация, вход, обновление токена, валидация, подтверждение email).
/// Refresh token в HTTP-only cookie (как в IdentifyController).
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/authentication")]
[Produces("application/json")]
public sealed class AuthenticationController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public AuthenticationController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    private string CookieDomain => _configuration["Domain"] ?? string.Empty;

    /// <summary>
    /// Регистрация по email и паролю. Возвращает access token; refresh устанавливается в cookie.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AccessTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new RegisterByEmailPasswordCommand(
                request.Email,
                request.Password,
                request.FirstName,
                request.LastName,
                request.Nickname,
                request.DateOfBirth,
                request.Sex,
                request.Subscribe,
                request.Patronymic,
                request.HasPatronymic),
            cancellationToken);
        if (result is null)
        {
            return BadRequest();
        }
        CookieHelper.SetRefreshTokenCookie(result.RefreshToken, Response.Cookies, CookieDomain);
        CookieHelper.SetAccessTokenCookie(result.AccessToken, Response.Cookies, CookieDomain);
        return Ok(new AccessTokenResponse(result.AccessToken));
    }

    /// <summary>
    /// Вход по email и паролю. Возвращает access token; refresh устанавливается в cookie.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AccessTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new LoginByEmailPasswordCommand(request.Email, request.Password),
            cancellationToken);
        if (result is null)
        {
            return Unauthorized();
        }
        CookieHelper.SetRefreshTokenCookie(result.RefreshToken, Response.Cookies, CookieDomain);
        CookieHelper.SetAccessTokenCookie(result.AccessToken, Response.Cookies, CookieDomain);
        return Ok(new AccessTokenResponse(result.AccessToken));
    }

    /// <summary>
    /// Обновление токенов. Refresh читается из cookie; новые токены устанавливаются в cookie.
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AccessTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        Request.Cookies.TryGetValue(CookieHelper.RefreshTokenCookieName, out string? refreshToken);
        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new RefreshTokenQuery(refreshToken), cancellationToken);
        if (result is null)
        {
            CookieHelper.ClearCookie(CookieHelper.RefreshTokenCookieName, Response.Cookies, CookieDomain);
            CookieHelper.ClearCookie(CookieHelper.AccessTokenCookieName, Response.Cookies, CookieDomain);
            return Unauthorized();
        }
        CookieHelper.SetRefreshTokenCookie(result.RefreshToken, Response.Cookies, CookieDomain);
        CookieHelper.SetAccessTokenCookie(result.AccessToken, Response.Cookies, CookieDomain);
        return Ok(new AccessTokenResponse(result.AccessToken));
    }

    /// <summary>
    /// Выход — очистка cookie с токенами.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Logout()
    {
        CookieHelper.ClearCookie(CookieHelper.RefreshTokenCookieName, Response.Cookies, CookieDomain);
        CookieHelper.ClearCookie(CookieHelper.AccessTokenCookieName, Response.Cookies, CookieDomain);
        return NoContent();
    }

    /// <summary>
    /// Валидация access token через Keycloak introspection.
    /// </summary>
    /// <param name="request">Токен для проверки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат проверки (IsActive).</returns>
    [HttpPost("validate")]
    [ProducesResponseType(typeof(KeycloakIntrospectionResultModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ValidateToken(
        [FromBody] ValidateTokenRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ValidateTokenQuery(request.Token), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Подтверждение email по коду из письма.
    /// </summary>
    /// <param name="request">Email и код.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>204 No Content при успехе.</returns>
    [HttpPost("confirm-email")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmEmail(
        [FromBody] ConfirmEmailRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new ConfirmEmailCommand(request.Email, request.Code),
            cancellationToken);
        return NoContent();
    }
}
