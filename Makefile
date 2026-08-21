-include .env

SOLUTION := ./TaskFlow.sln
API_PROJECT := ./TaskFlow.Api/TaskFlow.Api.csproj
INFRA_PROJECT := ./TaskFlow.Infrastructure/TaskFlow.Infrastructure.csproj
DOMAIN_PROJECT := ./TaskFlow.Domain/TaskFlow.Domain.csproj
BOOTSTRAPER_PROJECT := ./TaskFlow.Bootstraper/TaskFlow.Bootstraper.csproj

DB_CONNECTION := Host=$(DB_HOST);Port=$(DB_PORT);Database=$(DB_NAME);Username=$(DB_USER);Password=$(DB_PASS)

.PHONY: \
	format run restore build test clean \
	migrate_add migrate_upd \
	create new-api new-console new-lib \
	docker-build up down logs \
	commit push

# ----------------------------
# Project creation
# ----------------------------

type ?= webapi

check_name = @test -n "$(name)" || \
	(echo "Error: 'name' is required. Example: make create name=Auth type=webapi" && exit 1)


create:
	$(check_name)
	dotnet new $(type) -n TaskFlow.$(name) --no-restore
	dotnet sln $(SOLUTION) add TaskFlow.$(name)/TaskFlow.$(name).csproj

new-api:
	@$(MAKE) create name=$(name) type=webapi

new-console:
	@$(MAKE) create name=$(name) type=console

new-lib:
	@$(MAKE) create name=$(name) type=classlib

new-test:
	@$(MAKE) create name=$(name) type=xunit


# ----------------------------
# .NET
# ----------------------------

format:
	dotnet format $(SOLUTION)

run:
	dotnet run --project $(API_PROJECT)

restore:
	dotnet restore $(SOLUTION)

build:
	dotnet build $(SOLUTION)

test:
	dotnet test $(SOLUTION)

clean:
	dotnet clean $(SOLUTION)


# ----------------------------
# EF Core migrations
# ----------------------------

migrate_add:
	$(check_name)
	dotnet ef migrations add "$(name)" \
		--project $(INFRA_PROJECT) \
		--startup-project $(API_PROJECT)

migrate_upd:
	@dotnet ef database update \
		--project $(INFRA_PROJECT) \
		--startup-project $(API_PROJECT) \
		--connection "$(DB_CONNECTION)"


# ----------------------------
# Git
# ----------------------------

check_message = @test -n "$(message)" || \
	(echo "Error: 'message' is required. Example: make commit message=\"Add auth\"" && exit 1)

add:
	git add .

commit:
	$(check_message)
	dotnet format $(SOLUTION)
	@git diff --quiet || \
		(echo "Formatting changed files. Review and stage them."; exit 1)
	git commit -m "$(message)"
push:
	git push
# ----------------------------
# Docker
# ----------------------------

docker-build:
	docker compose build

up:
	docker compose up -d

down:
	docker compose down

logs:
	docker compose logs -f
	