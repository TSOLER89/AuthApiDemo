namespace AuthApiDemo.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // Store hashed password, not plain text

        public string Role { get; set; } = "User"; // Default role is "User"

        public string? RefreshToken { get; set; } // Store refresh token for the user

        public DateTime? RefreshTokenExpiry { get; set; } // Expiry time for the refresh token

    }
}
