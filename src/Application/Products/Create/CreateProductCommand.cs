using Application.Abstractions.Messaging;
using Domain.Products;

namespace Application.Products.Create;

public sealed record CreateProductCommand(
    EggType EggType,
    decimal PricePerDozen,
    string Currency,
    int QuantityInDozens) : ICommand<Guid>;
