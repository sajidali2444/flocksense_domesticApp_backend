using Domain.Products;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Seed;

public sealed class DemoDataSeeder(ApplicationDbContext db)
{
    private const string DemoSellerPhone = "+920000000000";

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(u => u.PhoneNumber == DemoSellerPhone, cancellationToken))
        {
            return;
        }

        var seller = new User { Id = Guid.CreateVersion7(), PhoneNumber = DemoSellerPhone };
        db.Users.Add(seller);

        foreach (var (eggType, price) in new[] { (EggType.Desi, 600m), (EggType.Farm, 320m) })
        {
            db.Products.Add(new Product
            {
                Id = Guid.CreateVersion7(),
                SellerId = seller.Id,
                EggType = eggType,
                PricePerDozen = price,
                Currency = "PKR",
                QuantityInDozens = 100
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
