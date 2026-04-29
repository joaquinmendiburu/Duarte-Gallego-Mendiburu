namespace DarkKitchen.Application.DTOs.Order.Request;

public class GetOrdersRequest
{
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public string? Status { get; set; }
    public string? Address { get; set; }
}
