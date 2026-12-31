using MassTransit;
using NotificationService.Api.Services;
using UserService.Contracts.Message;

namespace NotificationService.Api.Consumers;

public class PasswordChangeVerificationConsumer(
    IEmailService emailService)
    : IConsumer<PasswordChangeVerificationEvent>
{
    public async Task Consume(
        ConsumeContext<PasswordChangeVerificationEvent> context)
    {
        var message = context.Message;

        await emailService.SendEmailAsync(
            message.Email,
            "Password Change Verification",
            $"Your verification code is: {message.VerificationCode}. " +
            "This code is valid for 5 minutes."
        );
    }
}
