FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore ApiGateway/ServiceBus.ApiGateway.NewWebApi/ServiceBus.ApiGateway.NewWebApi.csproj

RUN dotnet publish ApiGateway/ServiceBus.ApiGateway.NewWebApi/ServiceBus.ApiGateway.NewWebApi.csproj \
    -c Release \
    -o /app \
    /p:UseAppHost=false \
	/p:SkipEnsureGitHook=true

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app .
COPY deploy/settings/serilogsettings.json /app/serilogsettings.json
ENTRYPOINT ["dotnet", "ServiceBus.ApiGateway.NewWebApi.dll"]
