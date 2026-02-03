# OrderManagement

## Overview
OrderManagement is a backend (ASP.NET Core .NET 8) with SQL Server (EF Core) and MongoDB, plus an Angular frontend.

## Prerequisites
- .NET SDK 8
- SQL Server
- MongoDB
- Node.js + npm (for the frontend)

## Backend Configuration

### Connection Strings (`appsettings.json`)
Configure the following connection strings:
- `DefaultConnection` (SQL Server)
- `MongoDbConnection` (MongoDB server)
- `MongoDbDatabase` (MongoDB database name)

Example:

{ "ConnectionStrings": { "DefaultConnection": "Server=localhost;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;", "MongoDbConnection": "mongodb://localhost:27017", "MongoDbDatabase": "OrderManagement" } }



### Run Migrations
From `src/OrderManagement.Api`:


### Entity Framework Migrations

**Package Manager Console (Visual Studio)**

Upate-DataBase


### Run the API
From `src/OrderManagement.Api`:


Swagger will be available at:


## Frontend (Angular)
From the frontend folder:


The API allows CORS from:


## Notes
- SQL Server is the source of truth. MongoDB is used for read models.
- EF Core migrations run automatically on startup in development.
