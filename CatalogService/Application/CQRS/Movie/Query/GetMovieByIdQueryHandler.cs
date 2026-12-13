using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Movie.Query;

public record GetMovieByIdQuery(long Id) : IRequest<MovieResponse>;

public class GetMovieByIdQueryHandler(
    ApplicationContext context,
    ILogger<GetMovieByIdQueryHandler> logger,
    IDistributedCache cache)
    : IRequestHandler<GetMovieByIdQuery, MovieResponse>
{
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
    };

    public async Task<MovieResponse> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
    {
        var key = $"movie:getMovieById:{request.Id}";

        var cachedMovies = await cache.GetStringAsync(key, cancellationToken);

        if (!string.IsNullOrEmpty(cachedMovies))
        {
            logger.LogInformation(
                " movies  with Id {Id} found in cache", request.Id);
            return JsonSerializer.Deserialize<MovieResponse>(cachedMovies)!;
        }

        var result =
            await context.Movies
                         .AsNoTracking()
                         .Include(x => x.Category)
                         .Include(x => x.Studio)
                         .Include(x => x.Actors)
                         .FirstOrDefaultAsync(x => x.Id == request.Id)
                     ?? throw new ResourceNotFoundException("Movie not found.");

        var response = MovieMapping.ToResponse(result);

        await cache.SetStringAsync(
            key,
            JsonSerializer.Serialize(response),
            CacheOptions,
            cancellationToken);

        return response;
    }
}