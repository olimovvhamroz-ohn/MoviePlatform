using FluentValidation;
using MoviePlatform.Application.CQRS.Cart.Command;

namespace MoviePlatform.Validators.CartValidation;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(x => x.CartRequest.MovieId)
            .GreaterThan(0);
    }
}