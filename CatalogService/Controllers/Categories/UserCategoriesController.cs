using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviePlatform.Application.CQRS.Category.Query;
using MoviePlatform.Application.DTO.Response;

namespace MoviePlatform.Controllers.Categories;

[ApiController]
[Authorize]
[Route("api/categories")]
public class UserCategoriesController(IMediator mediator) : ControllerBase
{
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
}