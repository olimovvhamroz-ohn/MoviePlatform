using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Cart.Command;
using MoviePlatform.Application.CQRS.Cart.Query;
using MoviePlatform.Application.DTO.Request;

namespace MoviePlatform.Controllers;

[ApiController]
[Authorize]
[Route("api/cart")]
public class CartController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateCart
    ([FromBody] CartRequest request,
        CancellationToken cancellationToken)
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");

        var rsult = await mediator
            .Send(new CreateCartCommand(request, id), cancellationToken);
        return Ok(rsult);
    }


    [HttpDelete("deleteAll")]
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
        long movieId,
        CancellationToken cancellationToken)
    {
        var userId = User
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            return Unauthorized("UserId not found in JWT token.");

        var result = await mediator.Send(
            new DeleteCartCommand(movieId, id),
            cancellationToken);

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