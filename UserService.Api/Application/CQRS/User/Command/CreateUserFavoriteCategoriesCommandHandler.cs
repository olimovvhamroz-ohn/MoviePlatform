using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Api.Application.Services.Mapping;
using UserService.Api.Domain.DTO.Request;
using UserService.Api.Domain.DTO.Response;
using UserService.Api.Exceptions;
using UserService.Api.Infrastructure.Data;

namespace UserService.Api.Application.CQRS.User.Command;
public record CreateUserFavoriteCategoriesCommand(UserFavoriteCategoriesRequest Request,long UserId)
    :IRequest<List<FavoriteCategoriesResponse>>;
public class CreateUserFavoriteCategoriesCommandHandler(UserDbContext context)
    :IRequestHandler<CreateUserFavoriteCategoriesCommand,List<FavoriteCategoriesResponse>>
{
    public async Task<List<FavoriteCategoriesResponse>> Handle(CreateUserFavoriteCategoriesCommand request, CancellationToken cancellationToken)
    {
        var entities = UserFavoriteCategoriesMapping.ToEntity(request.Request, request.UserId);

        foreach (var entity in entities)
        {
            var exists= await context.UserFavoriteCategories.AnyAsync(x=>x.UserId
            ==entity.UserId && x.CategoryId==entity.CategoryId,cancellationToken);

            if (exists)
                throw new ResourceIsAlreadyExistException("Category already exists.");
        } 
        
        context.UserFavoriteCategories.AddRange(entities);

        await context.SaveChangesAsync(cancellationToken);

        return entities.Select(x => UserFavoriteCategoriesMapping
            .ToResponse(x)).ToList();
        
    }
}