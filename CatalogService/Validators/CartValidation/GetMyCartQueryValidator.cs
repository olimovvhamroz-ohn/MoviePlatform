using FluentValidation;
using MoviePlatform.Application.CQRS.Cart.Query;

namespace MoviePlatform.Validators.CartValidation;

public class GetMyCartQueryValidator : AbstractValidator<GetMyCartQuery>
{
    public GetMyCartQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Invalid UserId.");
    }
}