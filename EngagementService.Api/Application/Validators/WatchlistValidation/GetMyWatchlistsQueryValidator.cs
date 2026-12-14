using EngagementService.Api.Application.CQRS.Watchlist.Query;
using FluentValidation;

namespace EngagementService.Api.Application.Validators.WatchlistValidation;

public class GetMyWatchlistsQueryValidator: AbstractValidator<GetMyWatchlistsQuery>
{
    public GetMyWatchlistsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0.");
    }
}