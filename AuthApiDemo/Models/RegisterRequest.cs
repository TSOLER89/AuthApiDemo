using System.ComponentModel.DataAnnotations; //För att ASP.NET Core automatiskt ska kunna validera inkommande data.

namespace AuthApiDemo.Models
{
    public record RegisterRequest
    (
        [Required] string Email,
        [Required] string Name,
        [Required, MinLength(6)] string Password
    );
}