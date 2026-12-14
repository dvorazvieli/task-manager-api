# Task Manager API (.NET 8)

A REST API for managing study tasks by subject, built with ASP.NET Core and Entity Framework Core in a layered architecture.

Project of the .NET Core course, Software Engineering studies (2025).

![Swagger](screenshots/swagger.png)

## Architecture

```
TasksManagement/           Web API: controllers, request models (PostModel), dependency injection, Swagger
TasksManagement.core/      domain models and interfaces (repositories, services)
TasksManagement.service/   business logic (services)
TasksManagement.data/      EF Core DbContext, repositories, migrations
```

- Each layer depends on the interfaces in `core`, and the implementations are registered with ASP.NET Core dependency injection
- Repository pattern with a separate `SaveAsync` step in the service layer
- Async/await throughout
- Request models decouple the API contract from the database entities
- EF Core code-first migrations; one-to-many relationship Subject → Tasks

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/Subject` | all subjects |
| GET | `/api/Subject/{id}` | one subject (404 if missing) |
| POST | `/api/Subject` | add a subject |
| PUT | `/api/Subject/{id}` | update a subject |
| DELETE | `/api/Subject/{id}` | delete a subject |
| GET | `/api/Task` | all tasks |
| GET | `/api/Task/{id}` | one task (404 if missing) |
| POST | `/api/Task` | add a task (name, type, description, deadline, subjectId) |
| PUT | `/api/Task/{id}` | update a task |
| DELETE | `/api/Task/{id}` | delete a task |

## Tech stack

C#, .NET 8, ASP.NET Core Web API, Entity Framework Core 8, SQL Server LocalDB, Swagger (Swashbuckle).

## Running locally

Requires the .NET 8 SDK and SQL Server LocalDB (installed with Visual Studio).

```bash
dotnet tool install --global dotnet-ef        # once
dotnet ef database update --project TasksManagement.data --startup-project TasksManagement
dotnet run --project TasksManagement
```

Then open `http://localhost:5031/swagger`.

## Possible next steps

- Input validation (required fields, deadline in the future)
- Filtering tasks by subject and by deadline
- Authentication (JWT) and per-user tasks
- Unit tests for the service layer
