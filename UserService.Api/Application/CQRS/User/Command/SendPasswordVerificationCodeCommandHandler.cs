
using System.Security.Cryptography;
using System.Text;
using MediatR;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Domain.Entities;
using UserService.Api.Exceptions;
using UserService.Api.Infrastructure.Data;
using UserService.Contracts.Message;

namespace UserService.Api.Application.CQRS.User.Command;

public record SendPasswordVerificationCodeCommand(
    long UserId,
    string CurrentPassword
) : IRequest<bool>;

public class SendPasswordVerificationCodeCommandHandler(
    UserDbContext context,
    IPasswordHasher<UserEntity> passwordHasher,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<SendPasswordVerificationCodeCommand, bool>
{
    public async Task<bool> Handle(
        SendPasswordVerificationCodeCommand request,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(
            x => x.Id == request.UserId,
            cancellationToken);

        if (user == null)
            throw new ResourceNotFoundException(
                $"User with ID {request.UserId} not found.");

        var result = passwordHasher.VerifyHashedPassword(
            user,
            user.Password,
            request.CurrentPassword);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException(
                "Current password is incorrect.");

        var verificationCode =
            RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

        var codeHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(verificationCode)));

        user.PasswordChangeCodeHash = codeHash;
        user.PasswordChangeCodeExpiresAt = DateTime.UtcNow.AddMinutes(5);

        await context.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(
            new PasswordChangeVerificationEvent(
                user.Email,
                verificationCode),
            cancellationToken);

        return true;
    }
}
