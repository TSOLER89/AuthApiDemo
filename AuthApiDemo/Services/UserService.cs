using AuthApiDemo.Models;

namespace AuthApiDemo.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = new(); // In-memory user store
    private int _nextId = 1; // Simple auto-incrementing ID generator

    public UserService()
    {
        var admin = new User
        {
            Id = _nextId++,
            Email = "admin@example.com",
            Name = "Admin Adminsson",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = "Admin"
        };

        _users.Add(admin);
    }

    // Retrieve a user by email for authentication purposes
    public Task<User?> GetByEmailAsync(string email)
    {
        var user = _users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(user);
    }

    // Retrieve a user by ID for authorization purposes
    public Task<User?> GetByIdAsync(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }


    // Retrieve a user by refresh token for token renewal purposes
    public Task<User?> GetByRefreshTokenAsync(string refreshToken)
    {
        var user = _users.FirstOrDefault(u => u.RefreshToken == refreshToken);
        return Task.FromResult(user);
    }


    // Create a new user based on the registration request
    public Task<User> CreateAsync(RegisterRequest request)
    {
        var user = new User
        {
            Id = _nextId++,
            Email = request.Email,
            Name = request.Name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User"
        };

        _users.Add(user);
        return Task.FromResult(user);
    }

    // Validate the user's credentials during login
    public Task<User?> ValidatePasswordAsync(string email, string password)
    {
        var user = _users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        if (user is null)
            return Task.FromResult<User?>(null);

        var isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        return Task.FromResult(isValid ? user : null);
    }

    // Update the user's refresh token and its expiry time
    public Task UpdateRefreshTokenAsync(int userId, string? refreshToken, DateTime? expiry)
    {
        var user = _users.FirstOrDefault(u => u.Id == userId);

        if (user is not null)
        {
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = expiry;
        }

        return Task.CompletedTask; // No actual database update needed for in-memory store
    }
}