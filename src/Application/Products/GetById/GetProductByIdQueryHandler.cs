using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Products;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Products.GetById;

internal sealed class GetProductByIdQueryHandler(IApplicationDbContext db)
    : IQueryHandler<GetProductByIdQuery, GetProductByIdResponse>
{
    public async Task<Result<GetProductByIdResponse>> Handle(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        GetProductByIdResponse? product = await db.Products
            .AsNoTracking()
            .Where(p => p.Id == query.ProductId)
            .ProjectToResponse()
            .FirstOrDefaultAsync(cancellationToken);

        return product is null
            ? Result<GetProductByIdResponse>.Failure(ProductErrors.NotFound(query.ProductId))
            : Result<GetProductByIdResponse>.Success(product);
    }
}
