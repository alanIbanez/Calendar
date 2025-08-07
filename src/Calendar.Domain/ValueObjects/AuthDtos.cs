namespace Calendar.Domain.ValueObjects;

public record RegisterRequest(string Username, string Email, string Password, string TimeZoneId);
public record LoginRequest(string UsernameOrEmail, string Password);

public record AuthResponse(string AccessToken, DateTime ExpiresAtUtc, string TokenType = "Bearer");

public class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}