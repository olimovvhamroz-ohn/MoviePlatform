using FluentValidation;
using MoviePlatform.Application.CQRS.Movie.Query;

namespace MoviePlatform.Validators.MovieValidation;

public class GetTopMoviesQueryValidator
    : AbstractValidator<GetTopMoviesQuery>
{
    public GetTopMoviesQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);
    }
}