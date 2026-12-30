using Domain.Products;
using Riok.Mapperly.Abstractions;

namespace Application.Products.GetById;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
internal static partial class GetProductByIdMapper
{
    public static partial IQueryable<GetProductByIdResponse> ProjectToResponse(this IQueryable<Product> query);
}
