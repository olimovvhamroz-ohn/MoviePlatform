using Catalog.Contracts.Messages;
using MassTransit;
using NotificationService.Api.Services;
using UserService.Contracts.Contracts;

namespace NotificationService.Api.Consumers;

public class MovieCreatedEventConsumer : IConsumer<MovieCreatedEvent>
{
    private readonly IUserGrpcService _userGrpcService;
    private readonly IEmailService _emailService;

    public MovieCreatedEventConsumer(
        IUserGrpcService userGrpcService,
        IEmailService emailService)
    {
        _userGrpcService = userGrpcService;
        _emailService = emailService;
    }

    public async Task Consume(ConsumeContext<MovieCreatedEvent> context)
    {
        var movie = context.Message;

        var users = await _userGrpcService
            .GetUsersByFavoriteCategoryAsync(movie.CategoryId);

        foreach (var user in users)
        {
            await _emailService.SendEmailAsync(
                user.Email,
                $"New movie: {movie.Title}",
                $"Hello! A new movie '{movie.Title}' has been added to your favorite category."
            );
        }
    }
}