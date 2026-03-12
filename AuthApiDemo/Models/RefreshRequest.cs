using System.ComponentModel.DataAnnotations;

namespace AuthApiDemo.Models; // C# 13.0 record type for the refresh token request

public record RefreshRequest(
    [Required] string RefreshToken
);