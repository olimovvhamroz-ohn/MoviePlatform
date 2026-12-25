using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Application.CQRS.User.Command;
using UserService.Api.Application.CQRS.User.Query;
using UserService.Api.Domain.DTO.Request;

namespace UserService.Api.Controllers.Users;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUserController(IMediator mediator) : ControllerBase
{
   
    
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteUser(
        long id,
        CancellationToken cancellationToken)
    {
        await mediator.Send(
            new DeleteUserCommand(id),
            cancellationToken);

        return NoContent();
    }
    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateUser(
        long id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateUserCommand(id, request.Name, request.BirthDate),
            cancellationToken);

        return Ok(result);
    }
    [HttpGet]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
            new GetAllUsersQuery(page, pageSize),
            cancellationToken);

        return Ok(result);
    }
}