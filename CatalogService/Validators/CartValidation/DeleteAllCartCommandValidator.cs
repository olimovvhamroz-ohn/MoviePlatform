using FluentValidation;
using MoviePlatform.Application.CQRS.Cart.Command;

namespace MoviePlatform.Validators.CartValidation;

public class DeleteAllCartCommandValidator : AbstractValidator<DeleteAllCartCommand>
{
    public DeleteAllCartCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Invalid UserId.");
    }
}