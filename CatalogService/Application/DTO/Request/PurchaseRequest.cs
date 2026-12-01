namespace MoviePlatform.Application.DTO.Request;

public class PurchaseRequest
{
    public long MovieId { get; set; }
    public Decimal Price { get; set; }
}