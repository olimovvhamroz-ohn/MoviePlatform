using EngagementService.Api.Application.CQRS.Watchlist.Command;
using FluentValidation;

namespace EngagementService.Api.Application.Validators.WatchlistValidation;

public class DeleteAllWatchlistsCommandValidator : AbstractValidator<DeleteAllWatchlists>
{
    public DeleteAllWatchlistsCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0.");
    }
}