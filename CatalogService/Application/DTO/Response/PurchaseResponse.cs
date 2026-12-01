namespace MoviePlatform.Application.DTO.Response;

public class PurchaseResponse
{
    public long MovieId { get; set; }
    public long UserId { get; set; }
    public Decimal Price { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
}