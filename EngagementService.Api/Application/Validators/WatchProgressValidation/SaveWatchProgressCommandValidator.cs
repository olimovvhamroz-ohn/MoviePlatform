using EngagementService.Api.Application.CQRS.WatchProgress.Command;
using FluentValidation;

namespace EngagementService.Api.Application.Validators.WatchProgressValidation;

public class SaveWatchProgressCommandValidator : AbstractValidator<SaveWatchProgressCommand>
{
    public SaveWatchProgressCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0.");

        RuleFor(x => x.Request.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0.");

        RuleFor(x => x.Request.LastPosition)
            .GreaterThanOrEqualTo(0)
            .WithMessage("LastPosition cannot be negative.");
    }

}