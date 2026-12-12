using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Domain.Entities.Enums;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;
using UserService.Contracts.Contracts;

namespace MoviePlatform.Application.CQRS.Movie.Query;

public record RecommendationMovieQuery(long UserId)
    : IRequest<List<MovieResponse>>;

public class RecommendationMovieQueryHandler(
    IUserGrpcService userService,
    ApplicationContext context,
    ILogger<RecommendationMovieQueryHandler> logger,
    IDistributedCache cache
) : IRequestHandler<RecommendationMovieQuery, List<MovieResponse>>
{
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
    };

    public async Task<List<MovieResponse>> Handle(
        RecommendationMovieQuery request,
        CancellationToken cancellationToken)
    {
        var key = $"movie:recommendations:{request.UserId}";

        var cachedMovies = await cache.GetStringAsync(key, cancellationToken);

        if (!string.IsNullOrEmpty(cachedMovies))
        {
            logger.LogInformation(
                "Recommended movies for User {UserId} found in cache", request.UserId);
            return JsonSerializer.Deserialize<List<MovieResponse>>(cachedMovies)!;
        }

        var user = await userService.GetUserByIdAsync(request.UserId);
        if (user is null)
            throw new ResourceNotFoundException("User not found.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - user.BirthDate.Year;

        if (user.BirthDate > today.AddYears(-age))
            age--;

        var movies = await context.Movies
            .AsNoTracking()
            .Include(m => m.Category)
            .Include(m => m.Actors)
            .Include(m => m.Studio)
            .ToListAsync(cancellationToken);

        var recommendedMovies = movies
            .Where(movie =>
                movie.AgeRating == AgeRating.Default ||
                (movie.AgeRating == AgeRating.SixPlus && age >= 6) ||
                (movie.AgeRating == AgeRating.TwelvePlus && age >= 12) ||
                (movie.AgeRating == AgeRating.SixteenPlus && age >= 16) ||
                (movie.AgeRating == AgeRating.EighteenPlus && age >= 18))
            .ToList();

        var response = recommendedMovies.Select(movie => new MovieResponse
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
            Actors = new List<ActorResponse>(),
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