# GestionSolicitudes API

A RESTful Web API for managing service requests, built with ASP.NET Core, C#, Entity Framework Core, and PostgreSQL.

## Overview

GestionSolicitudes is a backend application designed to manage service requests through a RESTful API.

It supports creating, retrieving, updating, and deleting requests, with data validation, persistent storage, and centralized exception handling.

## Technologies

- **C#**
- **ASP.NET Core Web API (.NET 10)**
- **Entity Framework Core 10**
- **PostgreSQL**
- **Npgsql**
- **Swagger / OpenAPI**
- **Git and GitHub**

## Features

- Complete CRUD operations.
- PostgreSQL database integration.
- Entity Framework Core migrations.
- Asynchronous service operations.
- Data Transfer Objects (DTOs).
- Input validation using Data Annotations.
- Centralized exception handling middleware.
- API documentation with Swagger UI.
- Secure local configuration using .NET User Secrets.

## Project Structure

```text
GestionSolicitudes/
│
├── GestionSolicitudes.Api/
│   ├── Constants/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Middlewares/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Services/
│   ├── Program.cs
│   └── appsettings.json
│
├── .gitignore
├── GestionSolicitudes.slnx
└── README.md
```

## API Endpoints

Base URL: `http://localhost:5297`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Solicitudes` | Retrieve all requests |
| GET | `/api/Solicitudes/{id}` | Retrieve a request by ID |
| POST | `/api/Solicitudes` | Create a new request |
| PUT | `/api/Solicitudes/{id}` | Update an existing request |
| DELETE | `/api/Solicitudes/{id}` | Delete a request |

## Request Statuses

The API supports three request statuses:

- `Pendiente`
- `En proceso`
- `Finalizada`

Invalid status values are rejected through DTO validation.

## Getting Started

### Prerequisites

- .NET 10 SDK
- PostgreSQL
- Visual Studio 2026 or Visual Studio Code
- Git

### 1. Clone the repository

```bash
git clone https://github.com/laurhenals/GestionSolicitudes.git
```

### 2. Configure the database

Create a PostgreSQL database named:

```text
gestion_solicitudes_db
```

### 3. Configure the connection string

The application uses .NET User Secrets to store local database credentials.

From the project directory, configure the connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=gestion_solicitudes_db;Username=YOUR_USER;Password=YOUR_PASSWORD"
```

Replace the credentials with your local PostgreSQL configuration.

### 4. Apply database migrations

Using the Visual Studio Package Manager Console:

```powershell
Update-Database
```

### 5. Run the application

```bash
dotnet run
```

### 6. Open Swagger UI

Navigate to:

```text
http://localhost:5297/swagger
```

Swagger UI provides an interactive interface to explore and test the API endpoints.

## Architecture

The application follows a layered organization:

- **Controllers:** Handle HTTP requests and responses.
- **Services:** Contain application business logic.
- **Data:** Provides database access through Entity Framework Core.
- **Models:** Define the domain entities.
- **DTOs:** Define request and response data structures.
- **Middlewares:** Handle unexpected exceptions globally.
- **Constants:** Centralize allowed request statuses.

## Error Handling

The API uses HTTP status codes to communicate operation results:

| Status Code | Meaning |
|---|---|
| 200 | Successful request |
| 201 | Resource created |
| 204 | Resource updated or deleted |
| 400 | Validation error |
| 404 | Resource not found |
| 500 | Internal server error |


## Testing

The solution includes unit tests and integration tests using xUnit.

### Unit Tests

Unit tests validate the `SolicitudService` business logic using Entity Framework Core InMemory.

They cover:
- Creating a request.
- Retrieving all requests.
- Retrieving a request by ID.
- Handling non-existing requests.
- Updating existing requests.
- Deleting existing requests.
- Handling deletion of non-existing requests.

### Integration Tests

Integration tests use `WebApplicationFactory` to execute HTTP requests against the API.

The test environment replaces the PostgreSQL provider with an isolated Entity Framework Core InMemory database.

They cover:
- GET all requests (200 OK).
- GET an existing request (200 OK).
- GET a non-existing request (404 Not Found).
- POST a new request (201 Created).
- POST invalid request data (400 Bad Request).
- PUT an existing request (204 No Content).
- DELETE an existing request (204 No Content).

### Running Tests

From the solution directory, run:

```bash
dotnet test
```

The test suite currently contains:
- 7 unit tests.
- 7 integration tests.
- 14 tests in total.

## Future Improvements

- Frontend application using React and TypeScript.
- Automated unit and integration tests.
- Authentication and authorization.
- Improved API logging and monitoring.
- Deployment to a cloud environment.

## Author

Developed as part of a Full Stack development portfolio.

GitHub: [@laurhenals](https://github.com/laurhenals)

---

**Project:** GestionSolicitudes API  
**Repository:** https://github.com/laurhenals/GestionSolicitudes