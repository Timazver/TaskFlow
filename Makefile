include .env
SOLUTION := ./TaskFlow.sln
API_PROJECT := ./TaskFlow.Api/TaskFlow.Api.csproj
INFRA_PROJECT := ./TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj

.PHONY: format run restore migrate_add migrate_upd

format:
	dotnet format

run:
	dotnet run --project $(API_PROJECT)

restore:
	dotnet restore $(SOLUTION)

migrate_add:
	@test -n "$(name)" || (echo "Usage: make migrate_add name=MigrationName"; exit 1)
	dotnet ef migrations add "$(name)" \
	--project $(INFRA_PROJECT)  \
	--startup-project $(API_PROJECT) \

migrate_upd:
	dotnet ef database update \
	--project $(INFRA_PROJECT) \
	--connection "Host=${DB_HOST};Database=${DB_NAME};Username=${DB_USER};Password=${DB_PASS};"
