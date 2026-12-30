using Domain.Products;

namespace Application.Products.GetById;

public sealed class GetProductByIdResponse
{
    public Guid Id { get; init; }
    public Guid SellerId { get; init; }
    public EggType EggType { get; init; }
    public decimal PricePerDozen { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int QuantityInDozens { get; init; }
}
