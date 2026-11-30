using EngagementService.Api.Application.CQRS.Favorite.Query;
using FluentValidation;

namespace EngagementService.Api.Application.Validators.FavoriteValidation;

public class CheckFavoriteQueryValidator
    : AbstractValidator<CheckFavoriteQuery>
{
    public CheckFavoriteQueryValidator()
    {
        RuleFor(x => x.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0");
    }
}