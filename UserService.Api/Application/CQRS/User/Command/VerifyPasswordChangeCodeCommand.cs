
using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Domain.Entities;
using UserService.Api.Exceptions;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Command;

public record VerifyPasswordChangeCodeCommand(
    long UserId,
    string VerificationCode,
    string NewPassword
) : IRequest<bool>;

public class VerifyPasswordChangeCodeCommandHandler(
    UserDbContext context,
    IPasswordHasher<UserEntity> passwordHasher)
    : IRequestHandler<VerifyPasswordChangeCodeCommand, bool>
{
    public async Task<bool> Handle(
        VerifyPasswordChangeCodeCommand request,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(
            x => x.Id == request.UserId,
            cancellationToken);

        if (user == null)
            throw new ResourceNotFoundException(
                $"User with ID {request.UserId} not found.");

        if (string.IsNullOrWhiteSpace(user.PasswordChangeCodeHash) ||
            user.PasswordChangeCodeExpiresAt == null)
        {
            throw new UnauthorizedException(
                "Verification code not found.");
        }

        if (user.PasswordChangeCodeExpiresAt <= DateTime.UtcNow)
            throw new UnauthorizedException(
                "Verification code has expired.");

        var codeHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(request.VerificationCode)));

        if (!CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(user.PasswordChangeCodeHash),
                Convert.FromHexString(codeHash)))
        {
            throw new UnauthorizedException(
                "Invalid verification code.");
        }

        user.Password = passwordHasher.HashPassword(
            user,
            request.NewPassword);

        user.PasswordChangeCodeHash = null;
        user.PasswordChangeCodeExpiresAt = null;
        user.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
