using EngagementService.Api.Application.CQRS.WatchProgress.Command;
using EngagementService.Api.Application.DTO.Request;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Domain.Entities;

namespace EngagementService.Api.Mapping;

public static class WatchProgressMapping
{
    public static WatchProgresEntity ToEntity(
        SaveWatchProgressRequest request, long userId)
    {
        return new WatchProgresEntity
        {
            UserId = userId,
            MovieId = request.MovieId,
            LastPosition = request.LastPosition,
            UpdatedAt = DateTime.UtcNow
        };
    }


    public static SaveWatchProgressResponse ToResponse(WatchProgresEntity entity)
    {
        return new SaveWatchProgressResponse
        {
            Message = "Watch progress saved successfully.",
            MovieId = entity.MovieId,
            LastPosition = entity.LastPosition
        };
    }
}
