namespace MoviePlatform.Domain.Entities;

public class CartEntity:BaseEntity
{
    public long UserId { get; set; }
    public long MovieId { get; set; }
}