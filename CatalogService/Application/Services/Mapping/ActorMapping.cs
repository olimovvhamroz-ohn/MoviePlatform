using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Domain.Entities;

namespace MoviePlatform.Application.Services.Mapping;

public static class ActorMapping
{
    public static ActorEntity ToEntity(ActorRequest request)
    {
        return new ActorEntity
        {
            Name = request.Name,
            BirthDate = request.BirthDate,
            Biography = request.Biography
        };
    }
    
    public static ActorResponse ToResponse(ActorEntity entity)
    {
        return new ActorResponse
        {
            Name = entity.Name,
            BirthDate = entity.BirthDate,
            Biography = entity.Biography
        };
    }
}