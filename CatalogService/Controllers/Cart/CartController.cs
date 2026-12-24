using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Cart.Command;
using MoviePlatform.Application.CQRS.Cart.Query;
using MoviePlatform.Application.DTO.Request;

namespace MoviePlatform.Controllers.Cart;

[ApiController]
[Authorize]
[Route("api/cart")]
public class CartController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCart
    ([FromBody] CartRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await mediator
            .Send(new CreateCartCommand(request, userId), cancellationToken);
        return Ok(result);
    }

    [HttpDelete("deleteAll")]
    public async Task<IActionResult> DeleteAllCart(
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        await mediator.Send(new DeleteAllCartCommand(userId), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{movieId:long}")]
    public async Task<IActionResult> DeleteCart(
        long movieId,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        await mediator.Send(
            new DeleteCartCommand(movieId, userId),
            cancellationToken);

        return NoContent();
    }


    [HttpGet("my-cart")]
    public async Task<IActionResult> GetMyCart(
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new GetMyCartQuery(userId), cancellationToken);

        return Ok(result);
    }
}