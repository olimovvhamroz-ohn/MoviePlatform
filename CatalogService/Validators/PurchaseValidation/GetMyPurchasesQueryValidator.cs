using FluentValidation;
using MoviePlatform.Application.CQRS.Purchase.Query;

namespace MoviePlatform.Validators.PurchaseValidation;

public class GetMyPurchasesQueryValidator
    : AbstractValidator<GetMyPurchasesQuery>
{
    public GetMyPurchasesQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Invalid UserId.");
    }
}