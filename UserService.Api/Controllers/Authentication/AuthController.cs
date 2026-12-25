using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Application.CQRS.AuthService;
using UserService.Api.Application.CQRS.User.Command;
using UserService.Api.Domain.DTO.Request;
using UserService.Api.Domain.DTO.Response;

namespace UserService.Api.Controllers.Authentication;

[ApiController]
[Route("api/Auth")]
public class AuthController(ILogin login, IMediator mediator) : ControllerBase
{
    [HttpPost("Register")]
    public async Task<ActionResult<LoginResponse>> Create(RegisterRequest request, CancellationToken cancellationToken)
    {
        return await mediator.Send(new CreateUserCommand(request));
    }

    [HttpPost("Login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await login.LoginAsync(request));
    }

    [HttpPost("RefreshToken")]
    public async Task<ActionResult<LoginResponse>> RefreshToken(
        [FromBody] RefreshRequest refreshRequest,
        CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new RefreshCommand(refreshRequest), cancellationToken));
    }
}