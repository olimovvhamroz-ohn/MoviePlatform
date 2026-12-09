using Catalog.Contracts.Messages;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Consumers;

public class MovieRatingChangedConsumer(
    ApplicationContext db,
    ILogger<MovieRatingChangedConsumer> logger)
    : IConsumer<MovieRatingChanged>
{
    public async Task Consume(ConsumeContext<MovieRatingChanged> context)
    {
        var message = context.Message;

        var movie = await db.Movies
            .FirstOrDefaultAsync(m => m.Id == message.MovieId, context.CancellationToken);

        if (movie is null)
        {
            logger.LogWarning("Movie {MovieId} not found ", message.MovieId);
            return;
        }

        movie.AverageRating = message.AverageRating;
        movie.ReviewsCount = message.ReviewsCount;

        await db.SaveChangesAsync(context.CancellationToken);
    }
}