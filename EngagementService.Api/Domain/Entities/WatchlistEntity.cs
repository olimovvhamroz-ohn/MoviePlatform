namespace EngagementService.Api.Domain.Entities;

public class WatchlistEntity:BaseEntity
{
    public long UserId { get; set; }
    public long MovieId { get; set; }
}