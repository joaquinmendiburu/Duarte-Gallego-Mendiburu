namespace DarkKitchen.Application.DTOs.Session.Response;

public class LoginResponse
{
    public Guid Id { get; set; }
    public Guid Token { get; set; }
    public string Role { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}
