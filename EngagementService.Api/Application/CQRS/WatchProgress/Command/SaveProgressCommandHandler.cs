using Catalog.Contracts.Contracts;
using EngagementService.Api.Application.DTO.Request;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Exception;
using EngagementService.Api.Infrastructure.Data;
using EngagementService.Api.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.WatchProgress.Command;
public record SaveWatchProgressCommand(
    SaveWatchProgressRequest Request
    ,long UserId
) : IRequest<SaveWatchProgressResponse>;

public class SaveProgressCommandHandler(EngagementDbContext context,IMovieService service):IRequestHandler<SaveWatchProgressCommand,SaveWatchProgressResponse>
{
    public async  Task<SaveWatchProgressResponse> Handle(SaveWatchProgressCommand request, CancellationToken cancellationToken)
    {
        var movie = await service.GetMovieById(
            request.Request.MovieId);

        if (movie is null)
            throw new ResourceNotFoundException("Movie not found."); 
        
        var progress = await context.WatchProgresses
            .FirstOrDefaultAsync(x =>
                    x.UserId == request.UserId &&
                    x.MovieId == request.Request.MovieId,
                cancellationToken);
        
        if (progress is null)
        {
            progress = WatchProgressMapping.ToEntity(request.Request, request.UserId);
            context.WatchProgresses.Add(progress);
        }
        else
        {
            progress.LastPosition = request.Request.LastPosition;
            progress.UpdatedAt = DateTime.UtcNow;
        }
        await context.SaveChangesAsync(cancellationToken);

        return WatchProgressMapping.ToResponse(progress);
        
    }
}