using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Movie.Command;
using MoviePlatform.Application.CQRS.Movie.Query;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers;

[ApiController]
[Authorize]
[Route("api/movies")]
public class MoviesController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<MovieResponse>> Create(MovieRequest request)
    {
        return Ok(await mediator.Send(new CreateMovieCommand(request)));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteMovieCommand(id), cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:long}")]
    public async Task<ActionResult<MovieResponse>> Update(
        long id, MovieRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new UpdateMovieCommand(id, request), cancellationToken));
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