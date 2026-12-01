using FluentValidation;
using UserService.Api.Application.CQRS.User.Query;

namespace UserService.Api.Application.Validators.UserValidation;

public class GetUserByIdQueryValidator: AbstractValidator<GetUserByIdQuery>
{
    public GetUserByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}