using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Actor.Command;
using MoviePlatform.Application.CQRS.Actor.Query;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers;

[ApiController]
[Authorize]
[Route("api/actors")]
public class ActorsController(IMediator mediator) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ActorResponse>> Create(
        ActorRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new CreateActorCommand(request), cancellationToken));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ActorResponse>> GetById(long id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetActorByIdQuery(id), cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<List<ActorResponse>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return Ok(await mediator.Send(new GetAllActorsQuery(page, pageSize), cancellationToken));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteActorCommand(id), cancellationToken);
        
        return NoContent();
    }
}