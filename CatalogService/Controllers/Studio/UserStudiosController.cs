using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Studio.Query;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers.Studio;

[ApiController]
[Authorize]
[Route("api/studios")]
public class UserStudiosController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:long}")]
    public async Task<ActionResult<StudioResponse>> GetById(long id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetStudioByIdQuery(id), cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<List<StudioResponse>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return Ok(await mediator.Send(new GetAllStudiosQuery(page, pageSize), cancellationToken));
    }
}