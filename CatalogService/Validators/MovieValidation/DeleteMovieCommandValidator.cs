using FluentValidation;
using MoviePlatform.Application.CQRS.Movie.Command;

namespace MoviePlatform.Validators.MovieValidation;

public class DeleteMovieCommandValidator : AbstractValidator<DeleteMovieCommand>
{
    public DeleteMovieCommandValidator()
    {
        RuleFor(x => x.Id).NotNull().GreaterThan(0);
    }
}