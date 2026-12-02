using FluentValidation;
using MoviePlatform.Application.CQRS.Purchase.Command;

namespace MoviePlatform.Validators.PurchaseValidation;

public class CheckoutCommandValidator : AbstractValidator<CheckoutCommand>
{
    public CheckoutCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Invalid UserId.");
    }
}