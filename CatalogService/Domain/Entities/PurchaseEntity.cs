namespace MoviePlatform.Domain.Entities;

public class PurchaseEntity:BaseEntity
{
    public long MovieId { get; set; }
    public long UserId { get; set; }
    public Decimal Price { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime? StartedAt { get; set; }
}