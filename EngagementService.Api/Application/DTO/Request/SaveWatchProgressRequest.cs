namespace EngagementService.Api.Application.DTO.Request;

public class SaveWatchProgressRequest
{
    public long MovieId { get; set; }
    public double LastPosition { get; set; }
}