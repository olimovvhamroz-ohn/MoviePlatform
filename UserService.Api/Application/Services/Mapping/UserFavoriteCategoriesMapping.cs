using UserService.Api.Domain.DTO.Request;
using UserService.Api.Domain.DTO.Response;
using UserService.Api.Domain.Entities;

namespace UserService.Api.Application.Services.Mapping;

public class UserFavoriteCategoriesMapping
{
      
    public static List<UserFavoriteCategoriesEntity> ToEntity(
        UserFavoriteCategoriesRequest request,
        long userId)
    {
        return request.CategoryIds.Select(categoryId =>
            new UserFavoriteCategoriesEntity
            {
                UserId = userId,
                CategoryId = categoryId
            }).ToList();
    }
    
    public static FavoriteCategoriesResponse ToResponse(
        UserFavoriteCategoriesEntity entity)
    {
        return new FavoriteCategoriesResponse
        {
            Id = entity.Id,
            UserId = entity.UserId,
            CategoryId = entity.CategoryId
        };
    }
}