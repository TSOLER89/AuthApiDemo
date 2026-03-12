using AuthApiDemo.Models;

namespace AuthApiDemo.Services;

public interface IUserService
{
    Task<User?> GetByEmailAsync(string email); // For authentication
    Task<User?> GetByIdAsync(int id); // For retrieving user by ID
    Task<User> CreateAsync(RegisterRequest request); // For registering a new user
    Task<User?> ValidatePasswordAsync(string email, string password); // For validating user credentials
    Task UpdateRefreshTokenAsync(int userId, string? refreshToken, DateTime? expiry); // For updating refresh token
    Task<User?> GetByRefreshTokenAsync(string refreshToken); // For retrieving user by refresh token
}