using Microsoft.AspNetCore.Mvc;
using Moq; //Här använder vi Moq för att fejka services.
using AuthApiDemo.Controllers;
using AuthApiDemo.Models;
using AuthApiDemo.Services;

namespace AuthApiDemo.Tests;

public class AuthControllerTests
{
    private readonly Mock<IUserService> _userServiceMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();

    [Fact]
    public async Task Login_MedKorrektaCredentials_ReturnerarOkMedTokens()
    {
        var user = new User
        {
            Id = 1,
            Email = "admin@example.com",
            Name = "Admin",
            Role = "Admin",
            PasswordHash = "hash"
        };

        _userServiceMock
            .Setup(x => x.ValidatePasswordAsync("admin@example.com", "Admin123!"))
            .ReturnsAsync(user);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(It.IsAny<UserDto>()))
            .Returns("access-token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh-token");

        var controller = new AuthController(_userServiceMock.Object, _tokenServiceMock.Object);

        var result = await controller.Login(new LoginRequest("admin@example.com", "Admin123!"));

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<AuthResponse>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("access-token", response.AccessToken);
        Assert.Equal("refresh-token", response.RefreshToken);
    }

    [Fact]
    public async Task Login_MedFelCredentials_ReturnerarUnauthorized()
    {
        _userServiceMock
            .Setup(x => x.ValidatePasswordAsync("wrong@example.com", "bad"))
            .ReturnsAsync((User?)null);

        var controller = new AuthController(_userServiceMock.Object, _tokenServiceMock.Object);

        var result = await controller.Login(new LoginRequest("wrong@example.com", "bad"));

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Register_MedNyEmail_ReturnerarCreated()
    {
        var user = new User
        {
            Id = 2,
            Email = "new@example.com",
            Name = "New User",
            Role = "User",
            PasswordHash = "hash"
        };

        _userServiceMock
            .Setup(x => x.GetByEmailAsync("new@example.com"))
            .ReturnsAsync((User?)null);

        _userServiceMock
            .Setup(x => x.CreateAsync(It.IsAny<RegisterRequest>()))
            .ReturnsAsync(user);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(It.IsAny<UserDto>()))
            .Returns("access-token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh-token");

        var controller = new AuthController(_userServiceMock.Object, _tokenServiceMock.Object);

        var result = await controller.Register(new RegisterRequest("new@example.com", "New User", "secret123"));

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task Register_MedBefintligEmail_ReturnerarConflict()
    {
        var existingUser = new User
        {
            Id = 1,
            Email = "admin@example.com",
            Name = "Admin",
            Role = "Admin",
            PasswordHash = "hash"
        };

        _userServiceMock
            .Setup(x => x.GetByEmailAsync("admin@example.com"))
            .ReturnsAsync(existingUser);

        var controller = new AuthController(_userServiceMock.Object, _tokenServiceMock.Object);

        var result = await controller.Register(new RegisterRequest("admin@example.com", "Admin", "Admin123!"));

        Assert.IsType<ConflictObjectResult>(result);
    }
}