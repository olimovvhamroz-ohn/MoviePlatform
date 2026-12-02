using FluentValidation;
using MoviePlatform.Application.CQRS.Cart.Command;

namespace MoviePlatform.Validators.CartValidation;

public class DeleteCartCommandValidator : AbstractValidator<DeleteCartCommand>
{
    public DeleteCartCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Invalid UserId.");

        RuleFor(x => x.Request.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0.");
    }
}