using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Studio.Command;
using MoviePlatform.Application.CQRS.Studio.Query;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers;

[ApiController]
[Authorize]
[Route("api/studios")]
public class StudiosController(IMediator mediator) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<StudioResponse>> Create(
        StudioRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new CreateStudioCommand(request), cancellationToken));
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteStudioCommand(id), cancellationToken);

        return NoContent();
    }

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