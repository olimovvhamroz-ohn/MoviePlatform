using System.Security.Claims;
using EngagementService.Api.Application.CQRS.WatchProgress.Command;
using EngagementService.Api.Application.CQRS.WatchProgress.Query;
using EngagementService.Api.Application.DTO.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EngagementService.Api.Controllers.WatchProgress;

[ApiController]
[Route("api/watchProgress")]
[Authorize]
public class WatchProgressController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }

    [HttpPost]
    public async Task<IActionResult> SaveWatchProgress(
        [FromBody] SaveWatchProgressRequest request)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new SaveWatchProgressCommand(request, userId));

        return Ok(result);
    }
    
    [HttpGet("{movieId:long}")]
    public async Task<IActionResult> GetProgress(long movieId)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new GetProgressQuery(userId,movieId));

        return Ok(result);
    }
}