using System.Security.Claims;
using EngagementService.Api.Application.CQRS.WatchHistory.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EngagementService.Api.Controllers.WatchHistory;

[ApiController]
[Route("api/watchHistory")]
[Authorize]
public class WatchHistoryController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid UserId");

        return id;
    }

    [HttpGet]
    public async Task<IActionResult> GetWatchHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();

        var history = await mediator.Send(
            new GetWatchHistoryQuery(userId, page, pageSize),
            cancellationToken);

        return Ok(history);
    }
}