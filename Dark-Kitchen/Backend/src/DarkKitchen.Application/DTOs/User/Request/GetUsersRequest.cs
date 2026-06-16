namespace DarkKitchen.Application.DTOs.User.Request;

public class GetUsersRequest
{
    public string[]? Roles { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
