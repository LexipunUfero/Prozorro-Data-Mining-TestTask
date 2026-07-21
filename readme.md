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

*Migrations starts automatically  

### Tests
```
dotnet test
```

Unit tests spin up their own PostgreSQL container via Testcontainers (requires Docker to be accessible)  

## API Endpoints

GET  
/Analytics/TopCustomers/{count}  
top customers with the biggest cost of contracts  

GET  
/Analytics/TopSuppliers/{count}  
top suppliers with the biggest cost of contracts  

GET  
/Analytics/SavedMoney  
returns total economy in tenders (tender budget - sum of contracts at tender)  

POST  
/Analytics/Update  
call request to make import new data from the external API  

## Database Schema

Analytics endpoints read data from **materialized views**(`TopSuppliers`, `TopCustomers`, `TotalEconomy`) which refresh after imported new data from external API  
The external API's own ID is stored but not used as the primary key — it's kept as a separate, unique column for lookups.  

## Trade-offs

 - **services divided on API and Ingestion** - follows the task's own separation between ETL and Analytics Engine, and isolates the lightweight read path from the write-heavy ingestion path, reducing resource contention on the API.  
 
 - **Dapper + UNNEST** - it was chosen for heavy write to increase efficiency and decrease amount of requests but requests were not batched everywhere due to time  
 - **Adaptive concurrency limiter for requests to external API** - control active threads to find the most effective way to process data and can change limit based on responses from external API (for example 429 status code) or based on data process speed  
 - **Transactions are not used** - data is validated before being sent to the database, so the main risk transactions guard against (invalid data reaching the DB) is already mitigated upstream. If an individual insert fails mid-batch, the rows already written stay in the database instead of being rolled back — avoiding a full re-import and making it easier to identify exactly which records were skipped.  
 - **Materialized Views instead of aggregations** - refreshed only after each import, so analytics queries don't repeatedly recompute aggregations over millions of rows on every request. The trade-off is that analytics data can lag behind the latest import until the next refresh.  
