using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Purchase.Command;
using MoviePlatform.Application.CQRS.Purchase.Query;

namespace MoviePlatform.Controllers.Purchase;

[ApiController]
[Authorize]
[Route("api/purchase")]
public class PurchaseController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult>
        Checkout(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await mediator.Send(
            new CheckoutCommand(userId), cancellationToken);

        return Ok(result);
    }

    [HttpGet("my-purchase")]
    public async Task<IActionResult> GetMyPurchase(
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var result = await mediator.Send(new GetMyPurchasesQuery(userId), cancellationToken);
        return Ok(result);
    }
    
    [HttpPost("start/{movieId:long}")]
    public async Task<IActionResult> StartMovie(
        long movieId,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new StartMovieCommand(movieId, userId),
            cancellationToken);

        return Ok(result);
    }
}