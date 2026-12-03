using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Movie.Query;

public record SearchMoviesByNameQuery(string Title, long UserId)
    : IRequest<List<MovieResponse>>;

public class SearchMoviesByNameQueryHandler(ApplicationContext context)
    : IRequestHandler<SearchMoviesByNameQuery, List<MovieResponse>>
{
    public async Task<List<MovieResponse>> Handle(SearchMoviesByNameQuery request,
        CancellationToken cancellationToken)
    {
        var movies = await context.Movies
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Studio)
            .Where(x => x.Title.ToLower().Contains(request.Title.ToLower()))
            .ToListAsync(cancellationToken);
        
        return MovieMapping.ToResponse(movies);
    }
}