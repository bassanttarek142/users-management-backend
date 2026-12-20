# syntax=docker/dockerfile:1

# Build stage: restore and publish the API with the .NET 10 SDK.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, so this layer is cached until a project file changes.
COPY global.json Directory.Build.props .editorconfig ./
COPY src/UsersManagement.Api/UsersManagement.Api.csproj src/UsersManagement.Api/
RUN dotnet restore src/UsersManagement.Api/UsersManagement.Api.csproj

COPY src/ src/
RUN dotnet publish src/UsersManagement.Api/UsersManagement.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    -p:UseAppHost=false

# Runtime stage: only the ASP.NET Core runtime and the published app.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# The image listens on port 8080 and runs as the non-root "app" user that the base image provides.
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "UsersManagement.Api.dll"]
