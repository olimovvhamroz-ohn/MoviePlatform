using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Domain.DTO.Response;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Query;

public record GetMyFavoriteCategories(long UserId)
    : IRequest<List<FavoriteCategoriesResponse>>;

public class GetMyFavoriteCategoriesQueryHandler(UserDbContext context)
    : IRequestHandler<GetMyFavoriteCategories, List<FavoriteCategoriesResponse>>
{
    public async Task<List<FavoriteCategoriesResponse>> Handle(
        GetMyFavoriteCategories request,
        CancellationToken cancellationToken)
    {
        var myCategories = await context.UserFavoriteCategories
            .AsNoTracking()
            .Where(x => x.UserId == request.UserId)
           .Select(x => new FavoriteCategoriesResponse
           {
              Id = x.Id,
              UserId = x.UserId,
              CategoryId = x.CategoryId
           })
            .ToListAsync(cancellationToken);

        return myCategories;
    }
}