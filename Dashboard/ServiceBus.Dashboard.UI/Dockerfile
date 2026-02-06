FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore Dashboard/ServiceBus.Dashboard.UI/ServiceBus.Dashboard.UI.csproj \
	--source ./packages_local \
	--source https://api.nuget.org/v3/index.json

RUN dotnet publish Dashboard/ServiceBus.Dashboard.UI/ServiceBus.Dashboard.UI.csproj \
	--source ./packages_local \
	--source https://api.nuget.org/v3/index.json \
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
ENTRYPOINT ["dotnet", "ServiceBus.Dashboard.UI.dll"]
