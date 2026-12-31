using System.Security.Claims;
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
    private long GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user ID");

        return id;
    }
    
    [HttpGet("{id:long}")]
    public async Task<ActionResult<UserResponse>> GetById(long id, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new GetUserByIdQuery(id), cancellationToken));
    }


    [Authorize]
    [HttpPost("change-password/send-code")]
    public async Task<IActionResult> SendPasswordVerificationCode(
        [FromBody] ChangePasswordVerificationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var result = await mediator.Send(
            new SendPasswordVerificationCodeCommand(
                userId,
                request.CurrentPassword),
            cancellationToken);

        return Ok(result);
    }
    
    [Authorize]
    [HttpPost("change-password/verify")]
    public async Task<IActionResult> VerifyPasswordChangeCode(
        [FromBody] VerifyPasswordChangeCodeRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var result = await mediator.Send(
            new VerifyPasswordChangeCodeCommand(
                userId,
                request.VerificationCode,
                request.NewPassword),
            cancellationToken);

        return Ok(new
        {
            Success = result,
            Message = "Password changed successfully."
        });
    }

}