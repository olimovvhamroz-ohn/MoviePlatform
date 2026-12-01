using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Application.DTO.Response;
using UserService.Api.Application.Services.Mapping;
using UserService.Api.Exceptions;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Query;
public record GetUserByIdQuery(long Id) : IRequest<UserResponse>;
public class GetUserByIdQueryHandler(UserDbContext context) : IRequestHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<UserResponse> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users.AsNoTracking()
                       .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
                   ?? throw new ResourceNotFoundException($"User {request.Id} not found.");

        return UserMapping.ToResponse(user);
    }
}