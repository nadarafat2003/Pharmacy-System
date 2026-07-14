using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.DTOs.Auth;
using PharmacySystem.Application.Interfaces.IService;
namespace PharmacySystem.API.Controllers.Auth;

/// <summary>
/// Provides endpoints for user registration and authentication.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    /// <param name="authService">The authentication application service.</param>
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new pharmacy-system user.
    /// </summary>
    /// <remarks>
    /// Creates a user account after validating that the email address and
    /// username are unique, then returns a JWT access token.
    /// </remarks>
    /// <param name="request">The registration details.</param>
    /// <param name="cancellationToken">Cancels the asynchronous operation.</param>
    /// <returns>The access token and authenticated user information.</returns>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TokenResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        TokenResponse response = await _authService.RegisterAsync(request, cancellationToken);

        return Ok(response);
    }
    /// <summary>
    /// Authenticates an existing user.
    /// </summary>
    /// <remarks>
    /// Validates the supplied email address and password and returns a JWT
    /// access token when the credentials are valid.
    /// </remarks>
    /// <param name="request">The login credentials.</param>
    /// <param name="cancellationToken">Cancels the asynchronous operation.</param>
    /// <returns>The access token and authenticated user information.</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        TokenResponse response =
            await _authService.LoginAsync(request, cancellationToken);

        return Ok(response);
    }

}

