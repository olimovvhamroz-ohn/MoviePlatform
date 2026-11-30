
using Grpc.Net.Client;
using MagicOnion.Client;
using Microsoft.Extensions.DependencyInjection;
using UserService.Contracts.Contracts;

namespace UserService.Contracts.Services;

public static class UserServiceExtensions
{
    public static IServiceCollection AddUserServiceClient(
        this IServiceCollection services,
        string address)
    {
        services.AddSingleton<IUserGrpcService>(_ =>
            MagicOnionClient.Create<IUserGrpcService>(
                GrpcChannel.ForAddress(address)));

        return services;
    }
}