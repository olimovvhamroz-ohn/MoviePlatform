using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.WatchHistory.Query;

public record GetWatchHistoryQuery(
    long UserId,
    int Page,
    int PageSize
) : IRequest<List<WatchHistoryResponse>>;

public class GetWatchHistoryQueryHandler(EngagementDbContext context)
    : IRequestHandler<GetWatchHistoryQuery, List<WatchHistoryResponse>>
{
    public async Task<List<WatchHistoryResponse>> Handle(GetWatchHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var history = await context
            .WatchProgresses.Where(x => x.UserId == request.UserId).AsNoTracking()
            .OrderByDescending(x => x.UpdatedAt)
            .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
            .Select(x => new WatchHistoryResponse
            {
                UserId = x.UserId,
                MovieId = x.MovieId,
                LastPosition = x.LastPosition,
                UpdatedAt = x.UpdatedAt
            }).ToListAsync(cancellationToken);
        return history;
    }
}