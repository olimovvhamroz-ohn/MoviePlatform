using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Cart.Query;

public record GetMyCartQuery(long UserId) : IRequest<List<CartResponse>>;

public class GetMyCartQueryHandler(ApplicationContext context)
    : IRequestHandler<GetMyCartQuery,List<CartResponse>>
{
    public async Task<List<CartResponse>> Handle(
        GetMyCartQuery request,
        CancellationToken cancellationToken)
    {
        var cartItems = await context.Carts
            .Where(x => x.UserId == request.UserId)
            .ToListAsync(cancellationToken);

        return CartMapping.ToResponse(cartItems);
    }
}