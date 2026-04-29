namespace DarkKitchen.Application.DTOs.Order.Response;

public class OrderClientBasicResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
