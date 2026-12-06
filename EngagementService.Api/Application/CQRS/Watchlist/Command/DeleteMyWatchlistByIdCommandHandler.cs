using EngagementService.Api.Exception;
using EngagementService.Api.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.Watchlist.Command;

public record DeleteMyWatchlistById(long MovieId, long UserId) : IRequest<bool>;

public class DeleteMyWatchlistByIdCommandHandler(EngagementDbContext context)
    :IRequestHandler<DeleteMyWatchlistById,bool>
{
    public async Task<bool> Handle(DeleteMyWatchlistById request, CancellationToken cancellationToken)
    {
        var watchlist =
            await context.Watchlist.FirstOrDefaultAsync(x =>
                x.MovieId == request.MovieId && x.UserId == request.UserId,cancellationToken);
        
        if(watchlist is null)
            throw new ResourceNotFoundException("You dont have this watchlist ");

        context.Remove(watchlist);
        await context.SaveChangesAsync(cancellationToken);
        return true;

    }
}