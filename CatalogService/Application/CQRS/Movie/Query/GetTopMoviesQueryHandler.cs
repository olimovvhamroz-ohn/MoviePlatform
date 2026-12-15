using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Movie.Query;

public record GetTopMoviesQuery(
    long UserId,
    int Page,
    int PageSize
) : IRequest<List<MovieResponse>>;

public class GetTopMoviesQueryHandler(
    ApplicationContext context,
    ILogger<GetTopMoviesQueryHandler> logger,
    IDistributedCache cache
) : IRequestHandler<GetTopMoviesQuery, List<MovieResponse>>
{
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
    };

    public async Task<List<MovieResponse>> Handle(
        GetTopMoviesQuery request,
        CancellationToken cancellationToken)
    {
        var key = $"movie:Top:{request.Page}:{request.PageSize}";

        var cachedMovies = await cache.GetStringAsync(key, cancellationToken);

        if (!string.IsNullOrEmpty(cachedMovies))
        {
            logger.LogInformation("Top movies found in cache");

            return JsonSerializer.Deserialize<List<MovieResponse>>(cachedMovies)!;
        }

        var movies = await context.Movies
            .AsNoTracking()
            .Include(m => m.Category)
            .Include(m => m.Studio)
            .OrderByDescending(m => m.AverageRating)
            .ThenByDescending(m => m.ReviewsCount)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var response = movies.Select(movie => new MovieResponse
        {
            Title = movie.Title,
            Price = movie.Price,
            Description = movie.Description,
            DurationInMinutes = movie.DurationInMinutes,
            ReleaseYear = movie.ReleaseYear,
            AverageRating = (double)movie.AverageRating,
            ReviewsCount = movie.ReviewsCount,
            AgeRating = movie.AgeRating,
            PosterUrl = movie.PosterUrl,
            CategoryId = movie.CategoryId,
            Category = new CategoryResponse
            {
                Title = movie.Category.Title
            },
            StudioId = movie.StudioId,
            Studio = new StudioResponse
            {
                Name = movie.Studio.Name
            }
        }).ToList();

        await cache.SetStringAsync(
            key,
            JsonSerializer.Serialize(response),
            CacheOptions,
            cancellationToken);

        return response;
    }
}
