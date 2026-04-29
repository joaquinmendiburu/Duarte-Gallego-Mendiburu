namespace DarkKitchen.Application.DTOs.Order.Response;

public class OrderItemSummaryResponse
{
    public string ProductCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
