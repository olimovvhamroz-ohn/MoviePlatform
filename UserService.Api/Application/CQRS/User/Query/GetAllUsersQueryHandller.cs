using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Application.Services.Mapping;
using UserService.Api.Domain.DTO.Response;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Query;

public record GetAllUsersQuery(int Page, int PageSize) : IRequest<List<UserResponse>>;
public class GetAllUsersQueryHandller(UserDbContext context):IRequestHandler<GetAllUsersQuery,List<UserResponse>>
{
    public async Task<List<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var user =await context.Users
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return user
            .Select(UserMapping.ToResponse)
            .ToList();
    }
}