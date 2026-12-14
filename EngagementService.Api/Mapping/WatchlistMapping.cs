using EngagementService.Api.Application.DTO.Request;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Domain.Entities;

namespace EngagementService.Api.Mapping;

public static class WatchlistMapping
{
    public static WatchlistEntity ToEntity(
        WatchlistRequest request, long userId)
    {
        return new WatchlistEntity
        {
            MovieId = request.MovieId,
            UserId = userId
        };
    }

    public static WatchlistResponse ToResponse(WatchlistEntity entity)
    {
        return new WatchlistResponse
        {
            Id = entity.Id,
            MovieId = entity.MovieId,
            UserId = entity.UserId
        };
    }
}