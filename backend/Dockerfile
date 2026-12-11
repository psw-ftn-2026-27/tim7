# Build context is backend/ (see compose.yaml in the repository root).

# Build stage: the .NET SDK restores and publishes Host.Api.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore Host.Api/Host.Api.csproj
RUN dotnet publish Host.Api/Host.Api.csproj --configuration Release --no-restore --output /app/publish

# Runtime stage: only the ASP.NET runtime and the published application, no SDK and no source code.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Host.Api.dll"]
