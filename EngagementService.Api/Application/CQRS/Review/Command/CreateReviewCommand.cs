using Catalog.Contracts.Contracts;
using EngagementService.Api.Application.DTO.Request;
using EngagementService.Api.Application.DTO.Response;
using EngagementService.Api.Application.Services;
using EngagementService.Api.Exception;
using EngagementService.Api.Infrastructure.Data;
using EngagementService.Api.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EngagementService.Api.Application.CQRS.Review.Command;

public record CreateReviewCommand(ReviewRequest Review, long UserId)
    : IRequest<ReviewResponse>;

public class CreateReviewCommandHandler(
    EngagementDbContext context,
    ILogger<CreateReviewCommandHandler> logger,
    IMovieService service,
    MovieRatingPublisher  ratingPublisher)
    : IRequestHandler<CreateReviewCommand, ReviewResponse>
{
    public async Task<ReviewResponse> Handle(
        CreateReviewCommand request,
        CancellationToken cancellationToken)
    {
        var movie = await service.GetMovieById(
            request.Review.MovieId);

        if (movie is null)
            throw new ResourceNotFoundException("Movie not found.");
        
        var isDuplicate = await context.Reviews.AnyAsync(
            x => x.UserId == request.UserId &&
                 x.MovieId == request.Review.MovieId,
            cancellationToken);

        if (isDuplicate)
            throw new ResourceIsAlreadyExistException(
                "You have already reviewed this movie");

        request.Review.UserId = request.UserId;

        var review = ReviewMapping.ToEntity(request.Review);

        context.Reviews.Add(review);
        await context.SaveChangesAsync(cancellationToken);

        await ratingPublisher.PublishAsync(review.MovieId, cancellationToken);
        
        logger.LogInformation(
            "Review {Id} created for movie {MovieId}",
            review.Id,
            review.MovieId);

        return ReviewMapping.ToResponse(review);
    }
}