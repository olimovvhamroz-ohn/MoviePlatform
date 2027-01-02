using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Application.Services.Mapping;
using UserService.Api.Domain.DTO.Request;
using UserService.Api.Domain.DTO.Response;
using UserService.Api.Exceptions;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Command;
public record UpdateUserCommand(long Id, UpdateUserRequest Request) : IRequest<UserResponse>;

public class UpdateMyProfileCommandHandler(UserDbContext context) : IRequestHandler<UpdateUserCommand, UserResponse>
{
    public async Task<UserResponse> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
                   ?? throw new ResourceNotFoundException($"User {request.Id} not found.");

        if (request.Request.Name != null)
        {
            user.Name = request.Request.Name;
        }

        if (request.Request.BirthDate.HasValue)
        {
            user.BirthDate = request.Request.BirthDate.Value;
        }

        if (request.Request.PhoneNumber != null &&
            user.PhoneNumber != request.Request.PhoneNumber)
        {
            var phoneNumberExist = await context.Users.AnyAsync(
                u => u.Id != request.Id &&
                     u.PhoneNumber == request.Request.PhoneNumber,
                cancellationToken);

            if (phoneNumberExist)
            {
                throw new ResourceIsAlreadyExistException(
                    $"Phone number already exists: {request.Request.PhoneNumber}");
            }

            user.PhoneNumber = request.Request.PhoneNumber;
        }

        await context.SaveChangesAsync(cancellationToken);
        return UserMapping.ToResponse(user);
    }
}