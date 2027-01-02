using FluentValidation;
using UserService.Api.Application.CQRS.User.Command;

namespace UserService.Api.Application.Validators.UserValidation;

public class VerifyPasswordChangeCodeCommandValidator
    : AbstractValidator<VerifyPasswordChangeCodeCommand>
{
    public VerifyPasswordChangeCodeCommandValidator()
    {
        RuleFor(x => x.VerificationCode)
            .NotEmpty()
            .WithMessage("Verification code is required.")
            .Length(6)
            .WithMessage("Verification code must be exactly 6 digits.")
            .Matches(@"^\d{6}$")
            .WithMessage("Verification code must contain only digits.");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("New password is required.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters.");
    }
}