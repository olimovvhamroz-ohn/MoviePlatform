using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Category.Command;
using MoviePlatform.Application.CQRS.Category.Query;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers;

[ApiController]
[Authorize]
[Route("api/categories")]
public class CategoriesController(IMediator mediator) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(
        CategoryRequest request)
    {
        var createCategory = await mediator.Send(new CreateCategoryCommand(request));

        return Ok(createCategory);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<CategoryResponse>> GetById(
        long id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetCategoryByIdQuery(id), cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return Ok(await mediator.Send(new GetAllCategoriesQuery(page, pageSize), cancellationToken));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCategoryCommand(id), cancellationToken);

        return NoContent();
    }
}