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
    [HttpPost]
    public async Task<ActionResult<MovieResponse>> Create(MovieRequest request)
        => Ok(await mediator.Send(new CreateMovieCommand(request)));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteMovieCommand(id), cancellationToken);
        return NoContent();
    }
    
    [HttpGet]
    public async Task<ActionResult<List<MovieResponse>>> GetAll(
        int page = 1, int pageSize = 10,
        long? categoryId = null, long? studioId = null,
        CancellationToken cancellationToken = default)
        => Ok(await mediator.Send(
            new GetAllMovieQuery(page, pageSize, categoryId, studioId), cancellationToken));

    [HttpPut("{id:long}")]
    public async Task<ActionResult<MovieResponse>> Update(
        long id, MovieRequest request, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new UpdateMovieCommand(id, request), cancellationToken));
    
    [HttpGet("recommendations")]
    public async Task<IActionResult> GetRecommendations()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");

        var result = await mediator.Send(
            new RecommendationMovieQuery(id));

        return Ok(result);
    }
    
    [HttpGet("search")]
    public async Task<IActionResult> SearchMoviesByName(
        [FromQuery] string title,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");

        var result = await mediator.Send(
            new SearchMoviesByNameQuery(title, id),
            cancellationToken);

        return Ok(result);
    }
}