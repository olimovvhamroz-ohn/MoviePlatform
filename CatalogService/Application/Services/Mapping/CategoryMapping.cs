using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Domain.Entities;

namespace MoviePlatform.Application.Services.Mapping;

public static class CategoryMapping
{
    public static CategoryEntity ToEntity(CategoryRequest request)
    {
        return new CategoryEntity
        {
            Title = request.Title
        };
    }


    public static CategoryResponse ToResponse(CategoryEntity entity)
    {
        return new CategoryResponse
        {
            Id = entity.Id,
            Title = entity.Title
        };
    }
}