namespace DarkKitchen.Application.DTOs.User.Request;

public class GetClientOrdersRequest
{
    public string? Status { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
}
