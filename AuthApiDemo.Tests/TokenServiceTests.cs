using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using AuthApiDemo.Models;
using AuthApiDemo.Services;

namespace AuthApiDemo.Tests;

public class TokenServiceTests
{
    private readonly ITokenService _tokenService;

    public TokenServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-hemlig-nyckel-for-enhetstester-minst-32-tecken!!",
                ["Jwt:Issuer"] = "https://test.example.com",
                ["Jwt:Audience"] = "https://test-app.example.com",
                ["Jwt:ExpirationMinutes"] = "60"
            })
            .Build();

        _tokenService = new TokenService(config);
    }

    [Fact]
    public void GenerateAccessToken_ReturnerarGiltigJwtSträng()
    {
        var user = new UserDto(1, "test@example.com", "Test", "User");
        var token = _tokenService.GenerateAccessToken(user);

        Assert.NotNull(token);
        Assert.Equal(3, token.Split('.').Length);
    }

    [Fact]
    public void GenerateAccessToken_InnehållerKorrektaClaims()
    {
        var user = new UserDto(42, "anna@example.com", "Anna", "Admin");
        var token = _tokenService.GenerateAccessToken(user);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var subClaim = jwt.Claims.FirstOrDefault(c =>
            c.Type == JwtRegisteredClaimNames.Sub || c.Type == ClaimTypes.NameIdentifier);

        var roleClaim = jwt.Claims.FirstOrDefault(c =>
            c.Type == ClaimTypes.Role || c.Type == "role");

        Assert.NotNull(subClaim);
        Assert.Equal("42", subClaim!.Value);

        Assert.NotNull(roleClaim);
        Assert.Equal("Admin", roleClaim!.Value);
    }

    [Fact]
    public void ValidateToken_MedGiltigToken_ReturnerarClaimsPrincipal()
    {
        var user = new UserDto(1, "test@example.com", "Test", "User");
        var token = _tokenService.GenerateAccessToken(user);

        var principal = _tokenService.ValidateToken(token);

        Assert.NotNull(principal);
    }

    
    [Fact]
    public void ValidateToken_MedManipuleradToken_ReturnerarNull()
    {
        var user = new UserDto(1, "test@example.com", "Test", "User");
        var token = _tokenService.GenerateAccessToken(user);

        var parts = token.Split('.');
        var manipuleradToken = $"{parts[0]}.abc.{parts[2]}";

        var result = _tokenService.ValidateToken(manipuleradToken);

        Assert.Null(result);
    }

   
    [Fact]
    public void GenerateRefreshToken_ReturnerarUnikaSträngar()
    {
        var token1 = _tokenService.GenerateRefreshToken();
        var token2 = _tokenService.GenerateRefreshToken();

        Assert.NotEqual(token1, token2);
    }
}