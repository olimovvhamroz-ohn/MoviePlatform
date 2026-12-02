using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Domain.Entities;

namespace MoviePlatform.Application.Services.Mapping;

public class CartMapping
{
    public static  CartEntity ToEntity(CartRequest cartRequest,long userId)
    {
        return new CartEntity
        {
            MovieId = cartRequest.MovieId,
            UserId = userId,

        };
    }

    public static CartResponse ToResponse(CartEntity cartEntity)
    {
        return new CartResponse
        {
            MovieId = cartEntity.MovieId,
            UserId = cartEntity.UserId,
        };
    }
    
    public static List<CartResponse> ToResponse(List<CartEntity> cartEntities)
    {
        return cartEntities.Select(cartEntity => new CartResponse
        {
            MovieId = cartEntity.MovieId,
            UserId = cartEntity.UserId,
        }).ToList();
    }
}