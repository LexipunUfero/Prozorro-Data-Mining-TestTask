# Prozorro Data Mining
## Description
Prozorro data collection and analytics service (electricity procurement, CPV 09310000-5).

## Stack
- **Backend**: .NET 8
- **Database**: PostgreSQL
- **ORM/Data access**: EF Core (CRUD) + Dapper (batch ingestion)
- **Messaging**: RabbitMQ
- **Frontend**: React + TypeScript (Vite)
- **Containing**: Docker Compose

## Architecture

The solution consists of two independent services: **API** and **Ingestion Service**.
They don't communicate directly with each other. The Ingestion Service periodically loads data from the Prozorro API into PostgreSQL — the interval is configurable and currently set to run once a day at 00:00. The API service mostly reads data from the database for analytics. 
The only interaction between them goes through RabbitMQ: the API can publish a message to trigger an on-demand data refresh, instead of waiting for the next scheduled ingestion run.
This separation keeps the read path (API, used by the dashboard) independent from the write-heavy ingestion path — a slow or failing ingestion run doesn't affect analytics availability.

## Requirements

- Docker + Docker Compose

## Run
```
docker compose -f dockerCompose/docker-compose.yml build
docker compose -f dockerCompose/docker-compose.yml up
```

will be run:
- PostgreSQL (`localhost:5432`)
- RabbitMQ (`localhost:5672`, UI on `localhost:15672`)
- API (`localhost:5100`)
- Ingestion-service (`localhost:5101`)
- Frontend (`localhost:5173`)
