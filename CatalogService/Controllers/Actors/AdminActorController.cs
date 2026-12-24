using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Actor.Command;
using MoviePlatform.Application.CQRS.Actor.Query;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers.Actors;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/actors")]
public class AdminActorController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ActorResponse>> Create(
        [FromBody] ActorRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(
            new CreateActorCommand(request), cancellationToken));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ActorResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(
            new GetActorByIdQuery(id), cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<List<ActorResponse>>> GetAll(
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        return Ok(await mediator.Send(
            new GetAllActorsQuery(page, pageSize), cancellationToken));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        await mediator.Send(
            new DeleteActorCommand(id), cancellationToken);

        return NoContent();
    }
}