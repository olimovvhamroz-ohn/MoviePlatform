using Catalog.Contracts.Contracts;
using Grpc.Net.Client;
using MagicOnion.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Contracts.Services;

public static class CatalogServiceExtensions
{
    public static IServiceCollection AddCatalogServiceClient(
        this IServiceCollection services)
    {
        services.AddSingleton<IMovieService>(_ =>
            MagicOnionClient.Create<IMovieService>(
                GrpcChannel.ForAddress("https://localhost:7273")));

        return services;
    }
}