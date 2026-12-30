using SharedKernel;

namespace Domain.Products;

public static class ProductErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("Products.NotFound", $"Product '{id}' was not found.");

    public static readonly Error AlreadyListed =
        Error.Conflict("Products.AlreadyListed", "You have already listed this egg type in this currency.");

    public static readonly Error SellerRequired =
        Error.Unauthorized("Products.SellerRequired", "A signed-in seller is required.");
}
