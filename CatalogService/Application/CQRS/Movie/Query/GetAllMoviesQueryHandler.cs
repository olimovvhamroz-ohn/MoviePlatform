using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Movie.Query;

public record GetAllMovieQuery(
    int Page,
    int PageSize,
    long? CategoryId,
    long? StudioId) : IRequest<List<MovieResponse>>;

public class GetAllMoviesQueryHandler(
    ApplicationContext context) : IRequestHandler<GetAllMovieQuery, List<MovieResponse>>
{
    public async Task<List<MovieResponse>> Handle(
        GetAllMovieQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = context.Movies
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Studio)
            .Include(x => x.Actors)
            .AsQueryable();

        if (request.CategoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == request.CategoryId);
        }

        if (request.StudioId.HasValue)
        {
            query = query.Where(x => x.StudioId == request.StudioId);
        }

        var movies = await query
            .OrderBy(x => x.Title)
            .ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return movies
            .Select(MovieMapping.ToResponse)
            .ToList();
    }
}