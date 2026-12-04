# syntax=docker/dockerfile:1
# Build from the repository root:
#   docker build -f src/Shelfwise.Api/Dockerfile -t shelfwise-api .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore first, so the layer is cached while only source files change.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/Shelfwise.Domain/Shelfwise.Domain.csproj src/Shelfwise.Domain/
COPY src/Shelfwise.Application/Shelfwise.Application.csproj src/Shelfwise.Application/
COPY src/Shelfwise.Infrastructure/Shelfwise.Infrastructure.csproj src/Shelfwise.Infrastructure/
COPY src/Shelfwise.Api/Shelfwise.Api.csproj src/Shelfwise.Api/
RUN dotnet restore src/Shelfwise.Api/Shelfwise.Api.csproj

COPY src/ src/
RUN dotnet publish src/Shelfwise.Api/Shelfwise.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
# The library's time zone (America/Sao_Paulo by default) must resolve inside the container:
# the Ubuntu-based aspnet image already ships tzdata and ICU (globalization-invariant mode is off),
# so nothing has to be installed. A slimmer base (e.g. chiseled) would need both added back.
WORKDIR /app
COPY --from=build /app ./

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# Non-root user provided by the .NET images (UID 1654).
USER $APP_UID
ENTRYPOINT ["dotnet", "Shelfwise.Api.dll"]
