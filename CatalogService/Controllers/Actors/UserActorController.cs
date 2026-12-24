using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Actor.Query;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers.Actors;

[ApiController]
[Authorize]
[Route("api/actors")]
public class UserActorController(IMediator mediator) : ControllerBase
{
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
}