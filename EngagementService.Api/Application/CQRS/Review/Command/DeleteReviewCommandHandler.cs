using EngagementService.Api.Application.Services;
using EngagementService.Api.Exception;
using EngagementService.Api.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.Review.Command;

public record DeleteReviewCommand(
    long MovieId,
    long UserId
) : IRequest<bool>;

public class DeleteReviewCommandHandler(
    EngagementDbContext context,
    MovieRatingPublisher  ratingPublishe)
    : IRequestHandler<DeleteReviewCommand, bool>
{
    public async Task<bool> Handle(
        DeleteReviewCommand request,
        CancellationToken cancellationToken)
    {
        var review = await context.Reviews.FirstOrDefaultAsync(
            x => x.UserId == request.UserId &&
                 x.MovieId == request.MovieId,
            cancellationToken);

        if (review == null)
        {
            throw new ResourceNotFoundException("Review not found");
        }

        context.Reviews.Remove(review);
        await context.SaveChangesAsync(cancellationToken);
        await ratingPublishe.PublishAsync(review.MovieId, cancellationToken);
        return true;
    }
}