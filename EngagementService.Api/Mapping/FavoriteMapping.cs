using EngagementService.Api.Application.DTO.Request;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Domain.Entities;

namespace EngagementService.Api.Mapping;

public static class FavoriteMapping
{
    public static FavoriteEntity ToEntity(
        FavoriteRequest request,
        long userId)
    {
        return new FavoriteEntity
        {
            UserId = userId,
            MovieId = request.MovieId
        };
    }

    public static FavoriteResponse ToResponse(
        FavoriteEntity entity)
    {
        return new FavoriteResponse
        {
            Id = entity.Id,
            UserId = entity.UserId,
            MovieId = entity.MovieId
        };
    }
}