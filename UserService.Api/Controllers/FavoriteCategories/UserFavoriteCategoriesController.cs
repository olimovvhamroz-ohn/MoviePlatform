using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Application.CQRS.User.Command;
using UserService.Api.Application.CQRS.User.Query;
using UserService.Api.Domain.DTO.Request;

namespace UserService.Api.Controllers.FavoriteCategories;

[ApiController]
[Route("api/favoriteCategories")]
[Authorize]
public class UserFavoriteCategoriesController(IMediator mediator) : ControllerBase
{
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] UserFavoriteCategoriesRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        return Ok(await mediator.Send
            (new CreateUserFavoriteCategoriesCommand(request, userId), cancellationToken));
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyFavoriteCategories(CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        return Ok(await mediator.Send
            (new GetMyFavoriteCategories(userId), cancellationToken));
    }
    
}