using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Movie.Command;
using MoviePlatform.Application.CQRS.Movie.Query;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers.Movies;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/movies")]
public class AdminMoviesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<MovieResponse>> Create(MovieRequest request)
    {
        return Ok(await mediator.Send(new CreateMovieCommand(request)));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteMovieCommand(id), cancellationToken);
        return NoContent();
    }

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
}