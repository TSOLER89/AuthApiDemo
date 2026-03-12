using System.IdentityModel.Tokens.Jwt; // For creating and validating JWT tokens
using System.Security.Claims;
using System.Security.Cryptography; // For generating secure random refresh tokens
using System.Text;
using Microsoft.IdentityModel.Tokens;
using AuthApiDemo.Models;

namespace AuthApiDemo.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateAccessToken(UserDto user)
    {
        var key = GetSigningKey();
        int expMinutes = int.Parse(_config["Jwt:ExpirationMinutes"] ?? "60"); // Default to 60 minutes if not configured

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };


        // Skapa token-descriptor med alla nödvändiga uppgifter
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expMinutes),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }

    // Genererar en säker slumpmässig refresh token
    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
    
    // Validerar en JWT-token och returnerar ClaimsPrincipal om token är giltig
    public ClaimsPrincipal? ValidateToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = GetSigningKey(),
            ValidateIssuer = true,
            ValidIssuer = _config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = _config["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        try
        {
            return handler.ValidateToken(token, validationParameters, out _);
        }
        catch
        {
            return null;
        }
    }

    // Hjälpmetod för att hämta den symmetriska nyckeln från konfigurationen
    private SymmetricSecurityKey GetSigningKey()
    {
        var keyStr = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT-nyckel saknas i konfigurationen!");

        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
    }
}