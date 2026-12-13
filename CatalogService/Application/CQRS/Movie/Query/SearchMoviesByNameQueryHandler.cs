using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Movie.Query;

public record SearchMoviesByNameQuery(string Title, long UserId)
    : IRequest<List<MovieResponse>>;

public class SearchMoviesByNameQueryHandler(ApplicationContext context,
    ILogger<SearchMoviesByNameQueryHandler> logger, 
    IDistributedCache cache)
    : IRequestHandler<SearchMoviesByNameQuery, List<MovieResponse>>
{
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
    };
    public async Task<List<MovieResponse>> Handle(SearchMoviesByNameQuery request,
        CancellationToken cancellationToken)
    {
        
        if (string.IsNullOrEmpty(request.Title))
            return new List<MovieResponse>();
        
        var key = $"movie:name:{request.Title}";

        var cachedMovies = await cache.GetStringAsync(key, cancellationToken);
        
        if (!string.IsNullOrEmpty(cachedMovies))
        {
            logger.LogInformation("Movies with title {Title} found in cache", request.Title);
            return JsonSerializer.Deserialize<List<MovieResponse>>(cachedMovies)!;
        }

        logger.LogInformation("Searching movies by title {Title} in database", request.Title);
        
        var movies = await context.Movies
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Studio)
            .Where(x => x.Title.Trim().ToLower().Contains(request.Title.Trim().ToLower()))
            .ToListAsync(cancellationToken);
        
        var response = MovieMapping.ToResponse(movies);
        
        await cache.SetStringAsync(
            key,
            JsonSerializer.Serialize(response),
            CacheOptions,
            cancellationToken);
        
        return response;
    }
}