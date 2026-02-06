FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore Dashboard/ServiceBus.Dashboard.Api/ServiceBus.Dashboard.Api.csproj

RUN dotnet publish Dashboard/ServiceBus.Dashboard.Api/ServiceBus.Dashboard.Api.csproj \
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
ENTRYPOINT ["dotnet", "ServiceBus.Dashboard.Api.dll"]
