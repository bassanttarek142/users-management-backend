# Users Management API (Backend)

[![CI](https://github.com/bassanttarek142/users-management-backend/actions/workflows/ci.yml/badge.svg)](https://github.com/bassanttarek142/users-management-backend/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10_LTS-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)

A REST API for managing the users of an online exam platform. It can create, list, search, filter, update and delete users, and each user can hold one or more roles (examinee, reviewer, admin, and so on).

![Swagger UI](docs/screenshots/swagger.png)

## About

I built this during my **full-stack internship at Qorrect**, an exam management platform. The task was to rebuild the platform's _Users_ module:

- **Backend** (this repository): ASP.NET Core Web API with EF Core and SQL Server
- **Frontend**: Angular 18, see [users-management-frontend](https://github.com/bassanttarek142/users-management-frontend) ([live demo](https://bassanttarek142.github.io/users-management-frontend/))

## Features

- **Users and roles**: full CRUD. Users and roles are linked many-to-many, and the eight platform roles are seeded by the first migration.
- **Search and filters**: search by full name or email; filter by role, gender, active and verified state.
- **Paging**: `?page=2&pageSize=20` returns one page, the total count and the number of pages.
- **Partial updates**: `PUT` changes only the fields you send.
- **Validation**: required fields, lengths, email and phone format, at least one role, unknown roles rejected.
- **Unique emails**: stored trimmed and in lower case; a duplicate gets `409 Conflict`.
- **One error format**: every error is [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457) JSON.
- **Documented**: Swagger UI describes every endpoint, its parameters and each response code.
- **Ready to run**: a Docker image, Docker Compose with SQL Server, and a `/health` endpoint.

## Tech stack

| Area            | Tools                                                             |
| --------------- | ----------------------------------------------------------------- |
| API             | .NET 10 (LTS), ASP.NET Core controllers, ProblemDetails           |
| Data            | Entity Framework Core 10, SQL Server, migrations                  |
| Docs            | Swashbuckle (OpenAPI 3) with XML comments                         |
| Tests           | xUnit, `WebApplicationFactory`, SQLite in memory, SQL Server in CI |
| Delivery        | Docker, Docker Compose, GitHub Actions                            |

## API

| Method   | Route              | What it does                           | Success              |
| -------- | ------------------ | -------------------------------------- | -------------------- |
| `GET`    | `/api/users`       | Lists users, with filters and paging   | `200`                |
| `GET`    | `/api/users/count` | Counts all users                       | `200`                |
| `GET`    | `/api/users/{id}`  | Gets one user with all their details   | `200`                |
| `POST`   | `/api/users`       | Creates a user                         | `201` + `Location`   |
| `PUT`    | `/api/users/{id}`  | Changes the fields that are sent       | `200`                |
| `DELETE` | `/api/users/{id}`  | Deletes a user                         | `204`                |
| `GET`    | `/health`          | Checks that the database answers       | `200` / `503`        |

`GET /api/users` takes these optional query parameters: `search`, `role`, `gender`, `isActive`, `isVerified`, `page` (default 1) and `pageSize` (default 20, at most 100).

**Roles**: `Admin`, `Manager`, `Supervisor`, `SubjectCreator`, `Teacher`, `Writer`, `Reviewer`, `Examinee`. Names are matched without regard to case.

### Examples

Create a user:

```http
POST /api/users
Content-Type: application/json

{
  "firstName": "Mona",
  "lastName": "Adel",
  "email": "Mona.Adel@example.com",
  "mobileNumber": "01012345678",
  "gender": "Female",
  "roles": ["Examinee"]
}
```

`201 Created`, with `Location: /api/users/1`:

```json
{
  "id": 1,
  "firstName": "Mona",
  "lastName": "Adel",
  "email": "mona.adel@example.com",
  "mobileNumber": "01012345678",
  "birthDate": null,
  "gender": "Female",
  "category1": null,
  "category2": null,
  "category3": null,
  "category4": null,
  "registrationDate": null,
  "subscriptionExpirationDate": null,
  "registrationCode": null,
  "identifier": null,
  "isVerified": false,
  "isActive": true,
  "createdAt": "2026-01-15T09:30:00Z",
  "roles": ["Examinee"]
}
```

List examinees, 10 per page, with `GET /api/users?role=examinee&pageSize=10`:

```json
{
  "items": [
    {
      "id": 1,
      "firstName": "Mona",
      "lastName": "Adel",
      "email": "mona.adel@example.com",
      "mobileNumber": "01012345678",
      "gender": "Female",
      "isVerified": false,
      "isActive": true,
      "roles": ["Examinee"]
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1
}
```

Errors are ProblemDetails. For example, the same email a second time gets `409 Conflict`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "A user with the email 'mona.adel@example.com' already exists.",
  "traceId": "00-3c9af923d48490637ee340f9bcd5c9b0-806911c86a1671aa-00"
}
```

Invalid input gets `400 Bad Request` with the errors of each field:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": ["The Email field is not a valid e-mail address."],
    "FirstName": ["The FirstName field is required."]
  }
}
```

The [`UsersManagement.Api.http`](src/UsersManagement.Api/UsersManagement.Api.http) file has a ready-made request for every endpoint.

## Getting started

### With Docker (nothing else to install)

```bash
git clone https://github.com/bassanttarek142/users-management-backend.git
cd users-management-backend
docker compose up --build
```

This starts SQL Server 2022 and the API. The API creates the database on startup. Open **http://localhost:8080/swagger**.

To stop, press `Ctrl+C`. `docker compose down -v` also deletes the database.

### With the .NET SDK

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and a SQL Server. On Windows, the LocalDB instance that comes with Visual Studio works with the default connection string.

```bash
dotnet tool restore                                           # installs dotnet-ef
dotnet ef database update --project src/UsersManagement.Api   # creates the database
dotnet run --project src/UsersManagement.Api --launch-profile http
```

Then open **http://localhost:5134/swagger**.

### Configuration

Each setting can come from `appsettings.json` or from an environment variable:

| Setting                               | Environment variable                   | Default                                   |
| ------------------------------------- | -------------------------------------- | ----------------------------------------- |
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | LocalDB, database `UsersManagement`       |
| `Database:MigrateOnStartup`           | `Database__MigrateOnStartup`           | `false`                                   |
| `Cors:AllowedOrigins`                 | `Cors__AllowedOrigins__0`, `__1`, …    | `http://localhost:4200` (Angular dev server) |

## Testing

```bash
dotnet test
```

The 53 integration tests start the real API in memory with `WebApplicationFactory` and call it over HTTP. Every test gets a new, empty database:

- **By default**: in-memory SQLite, so the tests run anywhere with nothing installed.
- **On SQL Server**: set `TEST_SQLSERVER_CONNECTION`, and each test gets its own SQL Server database, built with the real migrations and dropped afterwards:

  ```bash
  TEST_SQLSERVER_CONNECTION="Server=localhost,1433;User Id=sa;Password=<password>;TrustServerCertificate=True" dotnet test
  ```

### CI

[GitHub Actions](.github/workflows/ci.yml) runs three jobs on every push and pull request:

1. **Build and test**: formatting check (`dotnet format`), build with warnings treated as errors, a check that the migrations match the model, and the tests on SQLite.
2. **Test on SQL Server**: the same tests against SQL Server 2022.
3. **Docker image**: builds the image, starts it with Docker Compose, and calls `/health`, creates a user, lists users and fetches the OpenAPI document.

## Project structure

```text
src/UsersManagement.Api/
├── Controllers/UsersController.cs   HTTP endpoints, no business logic
├── Services/                        UserService: emails, roles, filters, paging, partial updates
├── Dtos/                            Request and response shapes
├── Errors/                          API exceptions and the handler that turns them into ProblemDetails
├── Data/ApplicationDbContext.cs     EF Core model, unique email index, seeded roles
├── Models/                          User and Role entities
├── Migrations/                      SQL Server migrations
└── Program.cs                       Services and the HTTP pipeline
tests/UsersManagement.Api.Tests/     Integration tests
Dockerfile, docker-compose.yml       Container image, and the API with SQL Server
```

## Roadmap

- Authentication and role-based access (JWT)
- A CSV import endpoint, to match the frontend's import
- Activate or deactivate many users in one request
- Connect the [frontend](https://github.com/bassanttarek142/users-management-frontend) to this API

## Author

**Bassant Tarek**: [GitHub](https://github.com/bassanttarek142)
