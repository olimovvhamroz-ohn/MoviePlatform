using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Domain.DTO.Response;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Query;

public record GetUsersByFavoriteCategoryQuery(long CategoryId)
    : IRequest<List<UserFavoriteCategoryUserResponse>>;

public class GetUsersByFavoriteCategoryQueryHandler(
    UserDbContext context)
    : IRequestHandler<GetUsersByFavoriteCategoryQuery,
        List<UserFavoriteCategoryUserResponse>>
{
    public async Task<List<UserFavoriteCategoryUserResponse>> Handle(
        GetUsersByFavoriteCategoryQuery request,
        CancellationToken cancellationToken)
    {
        var users = await context.UserFavoriteCategories
            .Where(x => x.CategoryId == request.CategoryId)
            .Join(
                context.Users,
                favorite => favorite.UserId,
                user => user.Id,
                (favorite, user) => new UserFavoriteCategoryUserResponse(
                    user.Id,
                    user.Email
                ))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return users;
    }
}