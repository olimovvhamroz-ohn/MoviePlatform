using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Movie.Query;

public record GetMovieByIdQuery(long Id) : IRequest<MovieResponse>;

public class GetMovieByIdQueryHandler(ApplicationContext context)
    : IRequestHandler<GetMovieByIdQuery, MovieResponse>
{
    public async Task<MovieResponse> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await context.Movies
                         .FirstOrDefaultAsync(x => x.Id == request.Id)
                     ?? throw new ResourceNotFoundException("Movie not foun");

        return MovieMapping.ToResponse(result);
    }
}