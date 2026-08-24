FROM mcr.microsoft.com/dotnet/sdk:10.0 AS base
WORKDIR /src

COPY ["TaskFlow.Api/TaskFlow.Api.csproj", "TaskFlow.Api/"]
COPY ["TaskFlow.Bootstraper/TaskFlow.Bootstraper.csproj", "TaskFlow.Bootstraper/"]
COPY ["TaskFlow.Domain/TaskFlow.Domain.csproj", "TaskFlow.Domain/"]
COPY ["TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj", "TaskFlow.Infrastructure/"]
RUN dotnet restore "./TaskFlow.Api/TaskFlow.Api.csproj"
COPY . .
RUN dotnet tool restore

FROM base AS build-ef-bundle
RUN dotnet ef migrations bundle \
    --self-contained \
    --target-runtime linux-amd64 \
    --output /app/ef_bundle \
    --project ./TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj \
    --startup-project ./TaskFlow.Api/TaskFlow.Api.csproj

FROM base AS build-task-flow
RUN dotnet publish "./TaskFlow.Api/TaskFlow.Api.csproj" \
    -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM mcr.microsoft.com/dotnet/runtime-deps:10.0 AS bundle-exec
WORKDIR /app
COPY --from=build-ef-bundle --chmod=755 /app/ef_bundle ./ef_bundle

RUN <<'EOF' cat > /app/migrate.sh
#!/bin/sh
set -eu

: "${DB_HOST:?DB_HOST is required}"
: "${DB_PORT:?DB_PORT is required}"
: "${DB_NAME:?DB_NAME is required}"
: "${DB_USER:?DB_USER is required}"
: "${DB_PASS:?DB_PASS is required}"

CONNECTION_STRING="Host=${DB_HOST};Port=${DB_PORT};Database=${DB_NAME};Username=${DB_USER};Password=${DB_PASS}"

exec ./ef_bundle --connection "$CONNECTION_STRING"
EOF
RUN chmod +x /app/migrate.sh
ENTRYPOINT ["./migrate.sh"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS api-exec
WORKDIR /app
COPY --from=build-task-flow /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "TaskFlow.Api.dll"]