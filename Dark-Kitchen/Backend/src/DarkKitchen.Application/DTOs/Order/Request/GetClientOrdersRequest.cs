namespace DarkKitchen.Application.DTOs.Order.Request;

public class GetClientOrdersRequest
{
    public string? Status { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
}
