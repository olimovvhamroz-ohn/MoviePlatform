using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Cart.Command;

public record DeleteAllCartCommand( long UserId) : IRequest<bool>;

public class DeleteAllCartCommandHandler(ApplicationContext context) : IRequestHandler<DeleteAllCartCommand, bool>
{
    public async Task<bool> Handle(
        DeleteAllCartCommand request,
        CancellationToken cancellationToken)
    {
        var cartItems = await context.Carts
            .Where(x => x.UserId == request.UserId)
            .ToListAsync(cancellationToken);

        if (cartItems.Count == 0)
            return false;

        context.Carts.RemoveRange(cartItems);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}