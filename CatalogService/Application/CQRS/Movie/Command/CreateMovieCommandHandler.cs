using Catalog.Contracts.Messages;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MoviePlatform.Application.DTO.Request;
using MoviePlatform.Application.DTO.Response;
using MoviePlatform.Application.Services.Mapping;
using MoviePlatform.Exceptions;
using MoviePlatform.Infrastructure.Data;

namespace MoviePlatform.Application.CQRS.Movie.Command;

public record CreateMovieCommand(MovieRequest MovieRequest) : IRequest<MovieResponse>;

public class CreateMovieCommandHandler(
    ApplicationContext context,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<CreateMovieCommand, MovieResponse>
{
    public async Task<MovieResponse> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
    {
        var isDuplicate = await context.Movies.AnyAsync(
            x => x.Title == request.MovieRequest.Title
                 && x.ReleaseYear == request.MovieRequest.ReleaseYear,
            cancellationToken);

        if (isDuplicate)
        {
            throw new ResourceIsAlreadyExistException("The record already exists");
        }

        var category = await context.Categories
                           .FirstOrDefaultAsync(x => x.Id == request.MovieRequest.CategoryId, cancellationToken)
                       ?? throw new ResourceNotFoundException("Category  not found");

        var studio = await context.Studios
                         .FirstOrDefaultAsync(x => x.Id == request.MovieRequest.StudioId, cancellationToken)
                     ?? throw new ResourceNotFoundException("Studio not found");


        var actors = await context.Actors
            .Where(x => request.MovieRequest.ActorIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (actors.Count != request.MovieRequest.ActorIds.Distinct().Count())
        {
            throw new ResourceNotFoundException(" Actor not found");
        }

        var movie = MovieMapping.ToEntity(request.MovieRequest);
        movie.Actors = actors;
        movie.Category = category;
        movie.Studio = studio;

        context.Add(movie);
        await context.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new MovieCreatedEvent(
            movie.Id,
            movie.Title,
            movie.CategoryId));
        return MovieMapping.ToResponse(movie);
    }
}