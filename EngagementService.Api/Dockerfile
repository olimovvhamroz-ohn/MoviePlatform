FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY LocalNuget/ /localnuget/

COPY EngagementService.Api/EngagementService.Api.csproj EngagementService.Api/
RUN dotnet restore EngagementService.Api/EngagementService.Api.csproj \
    --source /localnuget \
    --source https://api.nuget.org/v3/index.json

COPY EngagementService.Api/ EngagementService.Api/
RUN dotnet publish EngagementService.Api/EngagementService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EngagementService.Api.dll"]