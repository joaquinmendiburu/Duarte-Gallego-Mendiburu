namespace DarkKitchen.Application.DTOs.Order.Request;

public class GetMyOrdersRequest
{
    public string? Status { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
}
