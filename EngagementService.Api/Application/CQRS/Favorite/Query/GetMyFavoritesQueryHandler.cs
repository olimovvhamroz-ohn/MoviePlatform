using Catalog.Contracts.Contracts;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Infrastructure.Data;
using EngagementService.Api.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.Favorite.Query;

public record GetMyFavoritesQuery(
    long UserId,
    int Page,
    int PageSize
) : IRequest<List<FavoriteResponse>>;

public class GetMyFavoritesQueryHandler(EngagementDbContext context,IMovieService service)
    : IRequestHandler<GetMyFavoritesQuery, List<FavoriteResponse>>
{
    public async Task<List<FavoriteResponse>> Handle(
        GetMyFavoritesQuery request,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var favorites = await context.Favorites
            .AsNoTracking()
            .Where(x => x.UserId == request.UserId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        var movieIds = favorites
            .Select(x => x.MovieId)
            .ToHashSet();

        var movies = await service.GetMoviesByIds(
            movieIds.ToHashSet());
        return favorites
            .Select(FavoriteMapping.ToResponse)
            .ToList();
    }
}