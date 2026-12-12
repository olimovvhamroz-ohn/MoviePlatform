using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Domain.DTO.Request;
using UserService.Api.Domain.Entities;
using UserService.Api.Exceptions;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Command;

public record ChangePasswordCommand(
    ChangePasswordRequest Request,
    long UserId) : IRequest<bool>;

public class ChangePasswordCommandHandler(
    UserDbContext context,
    IPasswordHasher<UserEntity> passwordHasher)
    : IRequestHandler<ChangePasswordCommand, bool>
{
    public async Task<bool> Handle(
        ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Id == request.UserId, cancellationToken);

        if (user == null)
            throw new ResourceNotFoundException($"User whis {request.UserId} Not Found");

        var result = passwordHasher.VerifyHashedPassword(
            user,
            user.Password,
            request.Request.CurrentPassword);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException("Current password is incorrect.");

        user.Password = passwordHasher.HashPassword(
            user,
            request.Request.NewPassword);

        user.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}