using Catalog.Contracts.Contracts;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Exception;
using EngagementService.Api.Infrastructure.Data;
using EngagementService.Api.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.WatchProgress.Query;
public record GetProgressQuery(long UserId, long MovieId) :IRequest<SaveWatchProgressResponse>;
public class GetProgressQueryHandler(EngagementDbContext context,IMovieService service):IRequestHandler<GetProgressQuery,SaveWatchProgressResponse>
{
    public async Task<SaveWatchProgressResponse> Handle(GetProgressQuery request, CancellationToken cancellationToken)
    {
        var movie = await service.GetMovieById(
            request.MovieId);
        
        if (movie is null)
            throw new ResourceNotFoundException("Movie not found.");
        
        var progress = await context.WatchProgresses
             .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                    x.UserId == request.UserId &&
                    x.MovieId == request.MovieId,
                cancellationToken);
        
        if (progress is null)
            throw new ResourceNotFoundException("You dont have watch progress for this movie.");
        
        return WatchProgressMapping.ToResponse(progress);

    }
    
}