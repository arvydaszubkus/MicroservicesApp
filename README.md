# Microservices Demo (C# .NET 9)

This repository contains two simple Web API services:

- **UserService** (http://localhost:5001) → provides user lookup
- **OrderService** (http://localhost:5002) → creates orders, depends on UserService

## Run locally

In two terminals:

```bash
dotnet run --project UserService
dotnet run --project OrderService
