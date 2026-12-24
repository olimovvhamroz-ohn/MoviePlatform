using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Movie.Query;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers.Movies;

[ApiController]
[Authorize]
[Route("api/movies")]
public class UserMoviesController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }


    [HttpGet]
    public async Task<ActionResult<List<MovieResponse>>> GetAll(
        int page, int pageSize,
        long? categoryId, long? studioId,
        CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(
            new GetAllMovieQuery(page, pageSize, categoryId, studioId), cancellationToken));
    }

    [HttpGet("recommendations")]
    public async Task<IActionResult> GetRecommendations()
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new RecommendationMovieQuery(userId));

        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchMoviesByName(
        [FromQuery] string title,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new SearchMoviesByNameQuery(title, userId),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("topMovies")]
    public async Task<IActionResult> GetTopMovies(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new GetTopMoviesQuery(userId, page, pageSize),
            cancellationToken);

        return Ok(result);
    }
}