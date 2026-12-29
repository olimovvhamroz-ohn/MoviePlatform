using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Purchase.Command;

public record CheckoutCommand(long UserId) : IRequest<List<PurchaseResponse>>;
public class CheckoutCommandHandler(ApplicationContext context,ILogger<CheckoutCommandHandler>logger)
    :IRequestHandler<CheckoutCommand,List<PurchaseResponse>>
{
    public async Task<List<PurchaseResponse>> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {

        var cartItems = await context.Carts
            .Where(x => x.UserId == request.UserId)
            .ToListAsync(cancellationToken);
        
        if (cartItems.Count == 0)
        {
            throw new ResourceNotFoundException("Cart is empty");
        }
        
        var movieIds = cartItems.Select(x => x.MovieId).ToList();

        var movies = await context.Movies
            .Where(x => movieIds.Contains(x.Id))
            .ToListAsync(cancellationToken);
        
        if (movies.Count != cartItems.Count)
        {
            throw new ResourceNotFoundException("One or more movies were not found");
        }
        
        var existingPurchase = await context.Purchase
            .AnyAsync(x =>
                    x.UserId == request.UserId &&
                    movieIds.Contains(x.MovieId) &&
                    x.ExpirationDate > DateTime.UtcNow,
                cancellationToken);
        
        if (existingPurchase)
        {
            throw new ResourceNotFoundException(" you already have this movie");

        }
        
        var purchases = movies
            .Select(movie => PurchaseMapping.ToEntity(request.UserId, movie))
            .ToList();

        context.Purchase.AddRange(purchases);

        await context.SaveChangesAsync(cancellationToken);   
        context.Carts.RemoveRange(cartItems);

        await context.SaveChangesAsync(cancellationToken);   
        logger.LogInformation("Purchases created successfully for UserId: {UserId}", request.UserId);
        return purchases
            .Select(PurchaseMapping.ToResponse)
            .ToList();    }
}