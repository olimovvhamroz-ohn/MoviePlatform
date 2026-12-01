using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Cart.Command;

namespace MoviePlatform.Controllers;

[ApiController]
[Route("api/cart")]
public class CartController(IMediator mediator):ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateCart
    ([FromBody] CreateCartCommand request,
        CancellationToken cancellationToken)
    {
        var userId = 
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!long.TryParse(userId,out var id))
            return Unauthorized("UserId not found in JWT token.");
        var rsult =await mediator
            .Send(new CreateCartCommand(request.CartRequest,id),cancellationToken);
        return Ok(rsult);
        
    }
    
}