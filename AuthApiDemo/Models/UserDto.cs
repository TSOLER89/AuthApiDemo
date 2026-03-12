namespace AuthApiDemo.Models
{
    public record UserDto // Record type for user data transfer object (DTO)
    (
        int Id,
        string Email,
        string Name,
        string Role
    );
}
