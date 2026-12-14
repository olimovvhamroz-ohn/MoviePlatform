using EngagementService.Api.Application.CQRS.WatchProgress.Query;
using FluentValidation;

namespace EngagementService.Api.Application.Validators.WatchProgressValidation;

public class GetProgressQueryValidator: AbstractValidator<GetProgressQuery>
{
    public GetProgressQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0.");

        RuleFor(x => x.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0.");
    }
}