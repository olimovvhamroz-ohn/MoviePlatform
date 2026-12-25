using System.Security.Claims;
using EngagementService.Api.Application.CQRS.Review.Command;
using EngagementService.Api.Application.CQRS.Review.Query;
using EngagementService.Api.Application.DTO.Request;
using EngagementService.Api.Application.DTO.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EngagementService.Api.Controllers.Reviews;

[ApiController]
[Route("api/reviews")]
public class ReviewsController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ReviewResponse>> Create(
        [FromBody] ReviewRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        
        var result = await mediator.Send(
            new CreateReviewCommand(request, userId),
            cancellationToken);

        return Ok(result);
    }
    [Authorize]

    [HttpGet("movie/{movieId:long}")]
    public async Task<ActionResult<List<ReviewResponse>>> GetReviewsByMovie(
        long movieId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new GetReviewsByMovieQuery(movieId, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpGet("my/reviews")]
    public async Task<ActionResult<List<ReviewResponse>>> GetMyReviews(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new GetMyReviewsQuery(userId, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpPut]
    public async Task<ActionResult<ReviewResponse>> UpdateMyReview(
        [FromBody] UpdateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new UpdateReviewCommand(request, userId),
            cancellationToken);

        return Ok(result);
    }

    [Authorize]
    [HttpDelete("{movieId:long}")]
    public async Task<IActionResult> DeleteMyReview(
        long movieId,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        await mediator.Send(
            new DeleteReviewCommand(movieId, userId),
            cancellationToken);

        return NoContent();
    }
}
