using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Domain.Entities;

namespace MoviePlatform.Application.Services.Mapping;

public class PurchaseMapping
{
    public static PurchaseEntity ToEntity( long userId,MovieEntity entity)
    {
        var now = DateTime.UtcNow;
        
        return new PurchaseEntity
        {
            UserId = userId,
            MovieId = entity.Id,
            Price = entity.Price,
            PurchaseDate =now,
            ExpirationDate = now.AddDays(30),
            StartedAt = null
        };
    }

    public static PurchaseResponse ToResponse(PurchaseEntity entity)
    {
        return new PurchaseResponse()
        {
            MovieId = entity.MovieId,
            Price = entity.Price,
            PurchaseDate = entity.PurchaseDate,
            ExpirationDate = entity.ExpirationDate,
            UserId = entity.UserId
        };
    }
    
    public static List<PurchaseResponse> ToResponse(List<PurchaseEntity> entity)
    {
        return entity.Select(entiyes=> new PurchaseResponse
        {
            MovieId = entiyes.MovieId,
            Price = entiyes.Price,
            PurchaseDate = entiyes.PurchaseDate,
            ExpirationDate = entiyes.ExpirationDate,
            UserId = entiyes.UserId
            
        }).ToList();
    }
}