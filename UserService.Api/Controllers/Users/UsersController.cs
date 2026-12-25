using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Application.CQRS.User.Command;
using UserService.Api.Application.CQRS.User.Query;
using UserService.Api.Domain.DTO.Request;
using UserService.Api.Domain.DTO.Response;

namespace UserService.Api.Controllers.Users;

[ApiController]
[Route("api/users")]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:long}")]
    public async Task<ActionResult<UserResponse>> GetById(long id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetUserByIdQuery(id), cancellationToken));
    }
    
    [Authorize]
    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var userId = long.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var result = await mediator.Send(
            new ChangePasswordCommand(request, userId),
            cancellationToken);

        return Ok(result);
    }
}