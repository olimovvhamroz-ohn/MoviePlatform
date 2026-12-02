using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Purchase.Command;
using MoviePlatform.Application.CQRS.Purchase.Query;

namespace MoviePlatform.Controllers;

[ApiController]
[Authorize]

[Route("api/purchase")]
public class PurchaseController(IMediator mediator) : ControllerBase
{
    [HttpPost("checkout")]
    public async Task<IActionResult>
        Checkout(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");
        var rsult = await mediator.Send(new CheckoutCommand(id), cancellationToken);
        return Ok(rsult);
    }
    [HttpGet("my-purchase")]
    public async Task<IActionResult> GetMyPurchase(
        CancellationToken cancellationToken)
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");
        
        var result = await mediator.Send(new GetMyPurchasesQuery(id), cancellationToken);
        return Ok(result);
    }
}