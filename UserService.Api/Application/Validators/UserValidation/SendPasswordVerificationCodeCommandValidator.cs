using FluentValidation;
using UserService.Api.Application.CQRS.User.Command;

namespace UserService.Api.Application.Validators.UserValidation;



public class SendPasswordVerificationCodeCommandValidator
    : AbstractValidator<SendPasswordVerificationCodeCommand>
{
    public SendPasswordVerificationCodeCommandValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithMessage("Current password is required.");
    }
}