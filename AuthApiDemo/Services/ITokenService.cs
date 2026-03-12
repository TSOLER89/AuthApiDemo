using System.Security.Claims; // For working with claims-based identity
using AuthApiDemo.Models;


namespace AuthApiDemo.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(UserDto user); // access token based on user information
        string GenerateRefreshToken(); // refresh token for obtaining new access tokens without re-authentication
        ClaimsPrincipal? ValidateToken(string token); // validate the token and return the claims principal if valid
    }
}
