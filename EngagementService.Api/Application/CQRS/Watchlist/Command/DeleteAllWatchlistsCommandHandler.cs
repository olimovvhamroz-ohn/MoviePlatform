using EngagementService.Api.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.Watchlist.Command;
public record DeleteAllWatchlists( long UserId) : IRequest<bool>;

public class DeleteAllWatchlistsCommandHandler(EngagementDbContext context)
    :IRequestHandler<DeleteAllWatchlists,bool>
{
    public async Task<bool> Handle(DeleteAllWatchlists request, CancellationToken cancellationToken)
    {
        var watchlist =
            await context.Watchlist.Where(x => x.UserId == request.UserId).ToListAsync(cancellationToken);

        if (watchlist.Count == 00)
            return false;
        context.Watchlist.RemoveRange(watchlist);
        await context.SaveChangesAsync(cancellationToken);
        return true;

    }
}

