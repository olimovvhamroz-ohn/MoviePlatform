using FluentValidation;
using MoviePlatform.Application.CQRS.Cart.Command;

namespace MoviePlatform.Validators.CartValidation;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Invalid UserId.");

        RuleFor(x => x.CartRequest.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0.");
    }
}