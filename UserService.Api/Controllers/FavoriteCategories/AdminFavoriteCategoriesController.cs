using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Application.CQRS.User.Query;

namespace UserService.Api.Controllers.FavoriteCategories;
[ApiController]
[Route("api/admin/favoriteCategories")]
[Authorize(Roles = "Admin")]
public class AdminFavoriteCategoriesController(IMediator mediator)
    : ControllerBase
{
    [HttpGet("users-by-category/{categoryId:long}")]
    public async Task<IActionResult> GetUsersByFavoriteCategory(
        long categoryId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetUsersByFavoriteCategoryQuery(categoryId),
            cancellationToken);

        return Ok(result);
    }
}