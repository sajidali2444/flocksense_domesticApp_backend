using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Products;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Products.Create;

internal sealed class CreateProductCommandHandler(IApplicationDbContext db, IUserContext userContext)
    : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        if (userContext.UserId is not { } sellerId)
        {
            return Result<Guid>.Failure(ProductErrors.SellerRequired);
        }

        bool alreadyListed = await db.Products.AnyAsync(
            p => p.SellerId == sellerId && p.EggType == command.EggType && p.Currency == command.Currency,
            cancellationToken);

        if (alreadyListed)
        {
            return Result<Guid>.Failure(ProductErrors.AlreadyListed);
        }

        var product = new Product
        {
            Id = Guid.CreateVersion7(),
            SellerId = sellerId,
            EggType = command.EggType,
            PricePerDozen = command.PricePerDozen,
            Currency = command.Currency,
            QuantityInDozens = command.QuantityInDozens
        };

        product.Raise(new ProductCreatedDomainEvent(product.Id));
        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}
