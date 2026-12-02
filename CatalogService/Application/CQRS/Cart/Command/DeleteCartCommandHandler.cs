using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Cart.Command;

public record DeleteCartCommand(CartRequest Request, long UserId) : IRequest<bool>;

public class DeleteCartCommandHandler(ApplicationContext context) : IRequestHandler<DeleteCartCommand, bool>
{
    public async Task<bool> Handle(
        DeleteCartCommand request,
        CancellationToken cancellationToken)
    {
        var cartItem = await context.Carts
            .FirstOrDefaultAsync(x => x.MovieId == request.Request.MovieId
                                      && x.UserId == request.UserId, cancellationToken);

        if (cartItem == null)
        {
            return false;
        }

        context.Carts.Remove(cartItem);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}