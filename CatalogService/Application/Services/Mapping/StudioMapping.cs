using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Domain.Entities;

namespace MoviePlatform.Application.Services.Mapping;

public static class StudioMapping
{
    public static StudioEntity ToEntity(StudioRequest request)
    {
        return new StudioEntity
        {
            Name = request.Name,
            FoundYear = request.FoundYear
        };
    }
    
    public static StudioResponse ToResponse(StudioEntity entity)
    {
        return new StudioResponse
        {
            Name = entity.Name,
            FoundYear = entity.FoundYear
        };
    }
}