using Catalog.Contracts.Contracts;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Infrastructure.Data;
using EngagementService.Api.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.Watchlist.Query;
public record GetMyWatchlistsQuery(
    long UserId,
    int Page,
    int PageSize
) : IRequest<List<WatchlistResponse>>;
public class GetMyWatchlistsQueryHandler(EngagementDbContext context,IMovieService service)
    : IRequestHandler<GetMyWatchlistsQuery, List<WatchlistResponse>>
{
    public async Task<List<WatchlistResponse>> Handle(GetMyWatchlistsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var watchlist = await context.Watchlist
            .AsNoTracking()
            .Where(x => x.UserId == request.UserId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        var movieIds = watchlist
            .Select(x => x.MovieId)
            .ToHashSet();

        var movies = await service.GetMoviesByIds(
            movieIds.ToHashSet());
        return watchlist
            .Select(WatchlistMapping.ToResponse)
            .ToList();
    }
}