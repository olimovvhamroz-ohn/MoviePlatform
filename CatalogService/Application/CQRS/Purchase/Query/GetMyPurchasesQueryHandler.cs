using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Purchase.Query;

public record GetMyPurchasesQuery(long UserId) : IRequest<List<PurchaseResponse>>;

public class GetMyPurchasesQueryHandler(ApplicationContext context)
    : IRequestHandler<GetMyPurchasesQuery, List<PurchaseResponse>>
{
    public async Task<List<PurchaseResponse>> Handle(GetMyPurchasesQuery request, CancellationToken cancellationToken)
    {
        var purchases = await context.Purchase
            .Where(x => x.UserId == request.UserId)
            .ToListAsync(cancellationToken);

        return PurchaseMapping.ToResponse(purchases);
    }
}