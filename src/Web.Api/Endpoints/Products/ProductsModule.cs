using Application.Abstractions.Messaging;
using Application.Products.Create;
using Application.Products.GetById;
using Carter;
using Infrastructure.Authentication;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Products;

public sealed class ProductsModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.NewVersionedApi("Products")
            .MapGroup("/api/v{version:apiVersion}/products")
            .HasApiVersion(1)
            .RequireAuthorization();

        group.MapPost("/", [HasPermission("products.create")] async (
            CreateProductCommand command,
            ICommandHandler<CreateProductCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(command, cancellationToken);

            return result.IsSuccess
                ? Results.Created($"/api/v1/products/{result.Value}", new { id = result.Value })
                : CustomResults.Problem(result.Error);
        });

        group.MapGet("/{productId:guid}", [HasPermission("products.read")] async (
            Guid productId,
            IQueryHandler<GetProductByIdQuery, GetProductByIdResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(new GetProductByIdQuery(productId), cancellationToken);

            return result.IsSuccess ? Results.Ok(result.Value) : CustomResults.Problem(result.Error);
        });
    }
}
