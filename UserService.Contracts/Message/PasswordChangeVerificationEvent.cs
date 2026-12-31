namespace UserService.Contracts.Message;

public record PasswordChangeVerificationEvent(
    string Email,
    string VerificationCode
);