using FluentValidation;
using MoviePlatform.Application.CQRS.Movie.Query;

namespace MoviePlatform.Validators.MovieValidation;

public class SearchMoviesByNameQueryValidator
    : AbstractValidator<SearchMoviesByNameQuery>
{
    public SearchMoviesByNameQueryValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Movie title is required.")
            .MinimumLength(2)
            .WithMessage("Movie title must be at least 2 characters long.")
            .MaximumLength(100)
            .WithMessage("Movie title cannot exceed 100 characters.");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0.");
    }
}