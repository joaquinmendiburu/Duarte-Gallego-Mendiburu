namespace DarkKitchen.Application.DTOs.Product.Request;

public record GetProductsRequest
{
    public string? ProductLine { get; init; }
    public string[]? Category { get; init; }
    public string? Name { get; init; }
    public string? Code { get; init; }
    public bool? IsActive { get; init; }
}
