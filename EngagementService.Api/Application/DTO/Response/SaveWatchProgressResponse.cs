namespace EngagementService.Api.Application.DTO.Response;

public class SaveWatchProgressResponse
{
    public string Message { get; set; } = string.Empty;
    public long MovieId { get; set; }
    public double LastPosition { get; set; } 
}