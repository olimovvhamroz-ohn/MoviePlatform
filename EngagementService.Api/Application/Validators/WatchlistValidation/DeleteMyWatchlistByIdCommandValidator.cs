using EngagementService.Api.Application.CQRS.Watchlist.Command;
using FluentValidation;

namespace EngagementService.Api.Application.Validators.WatchlistValidation;

public class DeleteMyWatchlistByIdCommandValidator: AbstractValidator<DeleteMyWatchlistById>
{
    public DeleteMyWatchlistByIdCommandValidator()
    {
        RuleFor(x => x.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0.");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0.");
    }
}