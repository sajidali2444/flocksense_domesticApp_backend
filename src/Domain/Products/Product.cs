using SharedKernel;

namespace Domain.Products;

public sealed class Product : AuditableEntity, ISoftDeletable
{
    public Guid SellerId { get; set; }
    public EggType EggType { get; set; }
    public decimal PricePerDozen { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int QuantityInDozens { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedOn { get; set; }
}
