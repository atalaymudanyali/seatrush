.PHONY: up down db run test

up: ## Start PostgreSQL and the API in Docker
	docker compose up --build -d --wait

down: ## Stop everything (the data is kept)
	docker compose down

db: ## Start only PostgreSQL
	docker compose up -d --wait postgres

run: db ## Run the API on this machine, with PostgreSQL in Docker
	dotnet run --project src/Seatrush.Api -- migrate
	dotnet run --project src/Seatrush.Api

test: ## Run every test
	dotnet test
