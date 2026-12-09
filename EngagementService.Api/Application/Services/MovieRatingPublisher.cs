using EngagementService.Api.Infrastructure.Data;
using Catalog.Contracts.Messages;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.Services;

public class MovieRatingPublisher(
    EngagementDbContext context,
    IPublishEndpoint publishEndpoint)
{
    public async Task PublishAsync(long movieId, CancellationToken cancellationToken)
    {
        var reviews = await context.Reviews
            .Where(r => r.MovieId == movieId)
            .ToListAsync(cancellationToken);

        var count = reviews.Count;

        decimal average;

        if (count == 0)
        {
            average = 0m;
        }
        else
        {
            average = Math.Round(
                (decimal)reviews.Average(r => r.Rating), 2);
        }
        
       
        await publishEndpoint.Publish(
            new MovieRatingChanged(movieId, average, count),
            cancellationToken);
    }
}