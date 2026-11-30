using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Actor.Query;

public record GetAllActorsQuery(int Page, int PageSize) : IRequest<List<ActorResponse>>;

public class GetAllActorsQueryHandler(
    ApplicationContext context) : IRequestHandler<GetAllActorsQuery, List<ActorResponse>>
{
    public async Task<List<ActorResponse>> Handle(
        GetAllActorsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var actor = await context.Actors
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return actor
            .Select(ActorMapping.ToResponse)
            .ToList();    }
}