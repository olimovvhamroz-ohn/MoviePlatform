using Catalog.Contracts.Messages;
using MassTransit;
using NotificationService.Api.Services;
using UserService.Contracts.Contracts;

namespace NotificationService.Api.Consumers;

public class MovieCreatedEventConsumer(IUserGrpcService userGrpcService, IEmailService emailService)
    : IConsumer<MovieCreatedEvent>
{
    public async Task Consume(ConsumeContext<MovieCreatedEvent> context)
    {
        var movie = context.Message;

        var users = await userGrpcService
            .GetUsersByFavoriteCategoryAsync(movie.CategoryId);

        foreach (var user in users)
        {
            await emailService.SendEmailAsync(
                user.Email,
                $"New movie: {movie.Title}",
                $"Hello! A new movie '{movie.Title}' has been added to your favorite category."
            );
        }
    }
}