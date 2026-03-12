using System.ComponentModel.DataAnnotations; //För att ASP.NET Core automatiskt ska kunna validera inkommande data.


namespace AuthApiDemo.Models
{
    public record LoginRequest
    (
        [Required] string Email,
        [Required] string Password
    );
}
