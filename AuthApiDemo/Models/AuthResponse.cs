namespace AuthApiDemo.Models
{
    //För att ge ett tydligt standardsvar vid autentisering.
    public record AuthResponse (
        bool Success, // om autentiseringen lyckades eller inte
        string? AccessToken, // JWT-token för åtkomst
        string? RefreshToken, // Token för att uppdatera åtkomsttoken
        int ExpiresIn, // Tid i sekunder tills token går ut
        string? Error // Felmeddelande om autentiseringen misslyckades
        );

}
