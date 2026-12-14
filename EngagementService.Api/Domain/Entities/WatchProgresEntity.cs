namespace EngagementService.Api.Domain.Entities;

public class WatchProgresEntity
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long MovieId { get; set; }
    
    public double LastPosition { get; set; }
    public DateTime UpdatedAt { get; set; }
}