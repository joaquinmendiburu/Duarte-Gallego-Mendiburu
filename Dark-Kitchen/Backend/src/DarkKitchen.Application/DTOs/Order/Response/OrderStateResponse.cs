namespace DarkKitchen.Application.DTOs.Order.Response;

public class OrderStateResponse
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
