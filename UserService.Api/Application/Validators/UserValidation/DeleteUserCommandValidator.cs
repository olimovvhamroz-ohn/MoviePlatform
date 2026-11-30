using FluentValidation;
using UserService.Api.Application.CQRS.User.Command;

namespace UserService.Api.Application.Validators.UserValidation;
public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}