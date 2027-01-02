using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Purchase.Command;

public record StartMovieCommand(long MovieId, long UserId)
    : IRequest<bool>;

public class StartMovieCommandHandler(ApplicationContext context)
    : IRequestHandler<StartMovieCommand, bool>
{
    public async Task<bool> Handle(
        StartMovieCommand request,
        CancellationToken cancellationToken)
    {
        var purchase = await context.Purchase
            .Where(x =>
                x.UserId == request.UserId &&
                x.MovieId == request.MovieId)
            .OrderByDescending(x => x.PurchaseDate)
            .FirstOrDefaultAsync(cancellationToken);

        if (purchase == null)
        {
            throw new ResourceNotFoundException(
                "You haven't purchased this movie");
        }

        if (purchase.ExpirationDate <= DateTime.UtcNow)
        {
            throw new ResourceNotFoundException(
                "Your rental period has expired please purchase this movie again");
        }

        if (purchase.StartedAt == null)
        {
            var now = DateTime.UtcNow;

            purchase.StartedAt = now;
            purchase.ExpirationDate = now.AddHours(48);

            await context.SaveChangesAsync(cancellationToken);
        }

        return true;
    }
}