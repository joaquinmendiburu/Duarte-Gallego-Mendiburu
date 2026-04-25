namespace DarkKitchen.Application.DTOs.Promotion.Request;

public record AssociateProductRequest
{
    public Guid ProductId { get; init; }
}
