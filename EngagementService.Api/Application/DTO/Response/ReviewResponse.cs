namespace EngagementService.Api.Application.DTO.Response;

public class ReviewResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long MovieId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}