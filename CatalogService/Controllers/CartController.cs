using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Cart.Command;
using MoviePlatform.Application.CQRS.Cart.Query;

namespace MoviePlatform.Controllers;

[ApiController]
[Authorize]
[Route("api/cart")]
public class CartController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateCart
    ([FromBody] CreateCartCommand request,
        CancellationToken cancellationToken)
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");
        
        var rsult = await mediator
            .Send(new CreateCartCommand(request.CartRequest, id), cancellationToken);
        return Ok(rsult);
    }

    [HttpDelete("deletetAll")]
    public async Task<IActionResult> DeleteAllCart(
        CancellationToken cancellationToken)
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");
        var result = await mediator.Send(new DeleteAllCartCommand(id), cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{movieId:long}")]
    public async Task<IActionResult> DeleteCart(
        DeleteCartCommand request, CancellationToken cancellationToken)
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");
        
        var result = await mediator.Send(new DeleteCartCommand(request.Request, id), cancellationToken);
        return Ok(result);
    }


    [HttpGet("my-cart")]
    public async Task<IActionResult> GetMyCart(
        CancellationToken cancellationToken)
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");
        
        var result = await mediator.Send(new GetMyCartQuery(id), cancellationToken);
        return Ok(result);
    }
}