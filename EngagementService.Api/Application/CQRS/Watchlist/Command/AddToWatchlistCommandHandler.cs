using Catalog.Contracts.Contracts;
using EngagementService.Api.Application.DTO.Request;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Exception;
using EngagementService.Api.Infrastructure.Data;
using EngagementService.Api.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.Watchlist.Command;

public record AddToWatchlistCommand(WatchlistRequest Request, long UserId) : IRequest<WatchlistResponse>;
public class AddToWatchlistCommandHandler(EngagementDbContext context ,IMovieService service):IRequestHandler<AddToWatchlistCommand,WatchlistResponse>
{
    public async Task<WatchlistResponse> Handle(AddToWatchlistCommand request, CancellationToken cancellationToken)
    {
        var movie=await service.GetMovieById(request.Request.MovieId);
        
        if (movie is null)
            throw new ResourceNotFoundException("Movie not found.");
        
        var isDuplicate =
            await context.Watchlist.AnyAsync(x => 
                x.MovieId == request.Request.MovieId && x.UserId == request.UserId);
        
        if (isDuplicate)
        {
            throw new ResourceIsAlreadyExistException("You have already this movie");
        }
        
        var watchlistEntity= WatchlistMapping.ToEntity(request.Request,request.UserId);

       context.Add(watchlistEntity);
       await context.SaveChangesAsync(cancellationToken);
       return WatchlistMapping.ToResponse(watchlistEntity);
    }
}
