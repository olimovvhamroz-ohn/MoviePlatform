using MassTransit;
using NotificationService.Api.Consumers;
using NotificationService.Api.Services;
using UserService.Contracts.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PasswordChangeVerificationConsumer>();
    x.AddConsumer<MovieCreatedEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMq = builder.Configuration
            .GetSection("RabbitMq");

        cfg.Host(
            rabbitMq["Host"],
            "/",
            h =>
            {
                h.Username(rabbitMq["Username"]!);
                h.Password(rabbitMq["Password"]!);
            });

        cfg.ReceiveEndpoint("movie-created-queue", e =>
        {
            e.ConfigureConsumer<MovieCreatedEventConsumer>(context);
        });
        
        cfg.ReceiveEndpoint("password-change-verification-queue", e =>
        {
            e.ConfigureConsumer<PasswordChangeVerificationConsumer>(context);
        });
    });
});

builder.Services.AddUserServiceClient(
    builder.Configuration["GrpcSettings:UserServiceUrl"]!);

builder.Services.AddScoped<IEmailService, EmailService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();