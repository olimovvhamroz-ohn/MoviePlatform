using System.Security.Claims;
using EngagementService.Api.Application.CQRS.Watchlist.Command;
using EngagementService.Api.Application.CQRS.Watchlist.Query;
using EngagementService.Api.Application.DTO.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EngagementService.Api.Controllers.Watchlist;


[ApiController]
[Route("api/watchlist")]
[Authorize]
public class WatchlistController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetMyWatchlist(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new GetMyWatchlistsQuery(userId, page, pageSize));

        return Ok(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateFavorite(
        [FromBody] WatchlistRequest request)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new AddToWatchlistCommand(request, userId));

        return Ok(result);
    }
    
    [HttpDelete("deleteAll")]
    public async Task<IActionResult> DeleteAllWatchlist(
        CancellationToken cancellationToken)
    {
      var userId = GetUserId();
      
        var result = await mediator.Send(
            new DeleteAllWatchlists(userId), cancellationToken);
        return Ok(result);
    }
    
    [HttpDelete("{movieId:long}")]
    public async Task<IActionResult> DeleteWatchlist(long movieId,
        CancellationToken cancellationToken)
    {

        var userId = GetUserId();
        var result = await mediator.Send(
            new DeleteMyWatchlistById(movieId,userId),
            cancellationToken);

        return Ok(result);
    }
    
    
  
}