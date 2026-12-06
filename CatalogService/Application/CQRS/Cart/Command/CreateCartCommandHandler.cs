using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Cart.Command;
public record CreateCartCommand
    (CartRequest CartRequest,long UserId)
    :IRequest<CartResponse>;
    
public class CreateCartCommandHandler(ApplicationContext context,
    ILogger<CreateCartCommandHandler> loger):IRequestHandler<CreateCartCommand,CartResponse>
{
    public async Task<CartResponse> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        
        var movie = await context.Movies
            .FirstOrDefaultAsync(x => x.Id == request.CartRequest.MovieId ,cancellationToken);
        
        if (movie == null)
        {
            throw new ResourceNotFoundException("This Movie not found");
        }
        
        var cartExists = await context.Carts
             .AnyAsync(x => x.UserId ==
                            request.UserId && x
                                .MovieId==request.CartRequest.MovieId,cancellationToken);

          if (cartExists)
             throw new ResourceIsAlreadyExistException("Movie already exists in cart");
         
        var cart = CartMapping.ToEntity(request.CartRequest,
            request.UserId);
        
        context.Add(cart);
        await context.SaveChangesAsync(cancellationToken);
        loger.LogInformation("Your cart  Created");
        return CartMapping.ToResponse(cart);
    }
}