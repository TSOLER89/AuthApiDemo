using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthApiDemo.Models;
using AuthApiDemo.Services;

namespace AuthApiDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;

    public AuthController(IUserService userService, ITokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _userService.GetByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            return Conflict(new AuthResponse(
                false, null, null, 0, "E-postadressen används redan."));
        }

        var user = await _userService.CreateAsync(request);

        var userDto = new UserDto(user.Id, user.Email, user.Name, user.Role);
        var accessToken = _tokenService.GenerateAccessToken(userDto);
        var refreshToken = _tokenService.GenerateRefreshToken();

        await _userService.UpdateRefreshTokenAsync(
            user.Id,
            refreshToken,
            DateTime.UtcNow.AddDays(7));

        return Created(string.Empty, new AuthResponse(
            true, accessToken, refreshToken, 3600, null));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userService.ValidatePasswordAsync(request.Email, request.Password);

        if (user is null)
        {
            return Unauthorized(new AuthResponse(
                false, null, null, 0, "Felaktig e-post eller lösenord."));
        }

        var userDto = new UserDto(user.Id, user.Email, user.Name, user.Role);
        var accessToken = _tokenService.GenerateAccessToken(userDto);
        var refreshToken = _tokenService.GenerateRefreshToken();

        await _userService.UpdateRefreshTokenAsync(
            user.Id,
            refreshToken,
            DateTime.UtcNow.AddDays(7));

        return Ok(new AuthResponse(
            true, accessToken, refreshToken, 3600, null));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var user = await _userService.GetByRefreshTokenAsync(request.RefreshToken);

        if (user is null ||
            user.RefreshTokenExpiry is null ||
            user.RefreshTokenExpiry <= DateTime.UtcNow)
        {
            return Unauthorized(new AuthResponse(
                false, null, null, 0, "Ogiltig eller utgången refresh token."));
        }

        var userDto = new UserDto(user.Id, user.Email, user.Name, user.Role);
        var newAccessToken = _tokenService.GenerateAccessToken(userDto);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        await _userService.UpdateRefreshTokenAsync(
            user.Id,
            newRefreshToken,
            DateTime.UtcNow.AddDays(7));

        return Ok(new AuthResponse(
            true, newAccessToken, newRefreshToken, 3600, null));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        await _userService.UpdateRefreshTokenAsync(userId, null, null);

        return Ok(new { message = "Utloggad." });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var name = User.FindFirst(ClaimTypes.Name)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new
        {
            Id = userId,
            Email = email,
            Name = name,
            Role = role
        });
    }
}