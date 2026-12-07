# Build from the repository root:
#   docker build -f src/NovaCore.Tenancy.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Tenancy.Application/NovaCore.Tenancy.Application.csproj", "src/NovaCore.Tenancy.Application/"]
COPY ["src/NovaCore.Tenancy.Contracts/NovaCore.Tenancy.Contracts.csproj", "src/NovaCore.Tenancy.Contracts/"]
COPY ["src/NovaCore.Tenancy.Domain/NovaCore.Tenancy.Domain.csproj", "src/NovaCore.Tenancy.Domain/"]
COPY ["src/NovaCore.Tenancy.Infrastructure/NovaCore.Tenancy.Infrastructure.csproj", "src/NovaCore.Tenancy.Infrastructure/"]
COPY ["src/NovaCore.Tenancy.Persistence/NovaCore.Tenancy.Persistence.csproj", "src/NovaCore.Tenancy.Persistence/"]
COPY ["src/NovaCore.Tenancy.DbMigrator/NovaCore.Tenancy.DbMigrator.csproj", "src/NovaCore.Tenancy.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.Tenancy.DbMigrator/NovaCore.Tenancy.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Tenancy.DbMigrator/NovaCore.Tenancy.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.Tenancy.DbMigrator.dll"]
