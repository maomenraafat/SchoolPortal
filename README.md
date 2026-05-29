# SchoolPortal

SchoolPortal is a multi-container ASP.NET Core MVC application built with **.NET 10**, **Entity Framework Core**, **SQL Server**, and **Docker Compose**.

The application is split into two independent MVC services:

* **StudentsMvc**: manages student records and exposes student data through JSON endpoints.
* **GradesMvc**: manages grades and communicates with StudentsMvc over HTTP to display student names.
* **SQL Server**: runs in a Docker container and stores separate databases for students and grades.

---

## Features

### StudentsMvc

* Create, read, update, and delete students.
* Validate student forms using server-side validation.
* Enforce unique student emails.
* Expose JSON endpoints for service-to-service communication.

### GradesMvc

* Create, read, update, and delete grades.
* Store grades in a separate database.
* Store only `StudentId` instead of directly referencing the Student entity.
* Fetch student names from StudentsMvc using `HttpClient`.
* Continue working gracefully if StudentsMvc is unavailable.

### Infrastructure

* Multi-container setup using Docker Compose.
* SQL Server container with persistent volume storage.
* Automatic EF Core migrations on application startup.
* Environment-based configuration for connection strings and service URLs.

---

## Tech Stack

* ASP.NET Core MVC
* .NET 10
* C#
* Entity Framework Core
* SQL Server 2022
* Razor Views
* Bootstrap
* Docker
* Docker Compose
* HttpClient

---

## Architecture

```text
Browser
  |
  |--> StudentsMvc
  |       |
  |       └── StudentsDb
  |
  |--> GradesMvc
          |
          ├── GradesDb
          |
          └── HttpClient --> StudentsMvc JSON Endpoints
```

Inside Docker Compose, services communicate using Docker service names:

```text
grades-mvc  -->  http://students-mvc:8080
students-mvc --> sqlserver:1433
grades-mvc   --> sqlserver:1433
```

---

## Project Structure

```text
SchoolPortal/
├── docker-compose.yml
│
├── SchoolPortal.StudentsMvc/
│   ├── Controllers/
│   ├── Data/
│   ├── Migrations/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Views/
│   ├── Dockerfile
│   └── SchoolPortal.StudentsMvc.csproj
│
└── SchoolPortal.GradesMvc/
    ├── Clients/
    ├── Controllers/
    ├── Data/
    ├── Dtos/
    ├── Migrations/
    ├── Models/
    ├── Repositories/
    ├── Services/
    ├── ViewModels/
    ├── Views/
    ├── Dockerfile
    └── SchoolPortal.GradesMvc.csproj
```

---

## Database Design

The application uses one SQL Server container with two separate databases:

```text
StudentsDb
GradesDb
```

### StudentsDb

`StudentsDb` stores student records.

Main fields:

```text
Id
FirstName
LastName
Email
DateOfBirth
EnrollmentDate
```

### GradesDb

`GradesDb` stores grade records.

Main fields:

```text
Id
StudentId
CourseName
Score
GradeDate
Notes
```

`GradesMvc` stores `StudentId` only. It does not use a direct EF Core relationship to the Student entity. Student names are retrieved from StudentsMvc over HTTP.

---

## Service Communication

StudentsMvc exposes JSON endpoints:

```text
GET /Students/GetAll
GET /Students/GetById/{id}
```

GradesMvc calls these endpoints through a typed HTTP client.

Local development URL:

```text
http://localhost:5001
```

Docker Compose internal URL:

```text
http://students-mvc:8080
```

---

## Getting Started

### Prerequisites

Make sure you have installed:

* Docker Desktop
* .NET 10 SDK
* Git

Check Docker:

```bash
docker --version
```

Check .NET SDK:

```bash
dotnet --list-sdks
```

---

## Run with Docker Compose

Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY_NAME.git
cd YOUR_REPOSITORY_NAME
```

Start the full application:

```bash
docker compose up --build
```

This will start:

```text
sqlserver
students-mvc
grades-mvc
```

---

## Application URLs

StudentsMvc:

```text
http://localhost:5001/Students
```

GradesMvc:

```text
http://localhost:5002/Grades
```

Students JSON endpoints:

```text
http://localhost:5001/Students/GetAll
http://localhost:5001/Students/GetById/1
```

SQL Server:

```text
localhost:1433
```

---

## Docker Compose Services

| Service        | Description              | Host Port | Container Port |
| -------------- | ------------------------ | --------: | -------------: |
| `students-mvc` | Students MVC application |    `5001` |         `8080` |
| `grades-mvc`   | Grades MVC application   |    `5002` |         `8080` |
| `sqlserver`    | SQL Server database      |    `1433` |         `1433` |

---

## Environment Configuration

Docker Compose overrides application settings using environment variables.

Examples:

```text
ConnectionStrings__DefaultConnection
StudentsService__BaseUrl
DatabaseSettings__ApplyMigrationsOnStartup
ASPNETCORE_HTTP_PORTS
ASPNETCORE_ENVIRONMENT
```

The double underscore syntax maps to nested ASP.NET Core configuration sections.

Example:

```text
StudentsService__BaseUrl
```

maps to:

```json
{
  "StudentsService": {
    "BaseUrl": "..."
  }
}
```

---

## EF Core Migrations

Both MVC applications apply EF Core migrations automatically on startup.

Startup flow:

```text
Application starts
  -> Creates a service scope
  -> Resolves ApplicationDbContext
  -> Runs Database.MigrateAsync()
  -> Retries if SQL Server is not ready
```

This helps the application start correctly in Docker Compose, where SQL Server may take a few seconds before accepting connections.

---

## Testing the Application

### Test StudentsMvc

Open:

```text
http://localhost:5001/Students
```

Verify that you can:

* Add a student.
* Edit a student.
* View student details.
* Delete a student.
* Prevent duplicate student emails.

---

### Test Students JSON Endpoints

Open:

```text
http://localhost:5001/Students/GetAll
```

Expected example response:

```json
[
  {
    "id": 1,
    "firstName": "Ahmed",
    "lastName": "Ali"
  }
]
```

Open:

```text
http://localhost:5001/Students/GetById/1
```

Expected example response:

```json
{
  "id": 1,
  "firstName": "Ahmed",
  "lastName": "Ali"
}
```

---

### Test GradesMvc

Open:

```text
http://localhost:5002/Grades
```

Verify that you can:

* Add a grade.
* Select a student from the dropdown.
* View grade details.
* Edit a grade.
* Delete a grade.
* See student names in the grades table.

---

### Test Fallback Behavior

While Docker Compose is running, stop StudentsMvc:

```bash
docker compose stop students-mvc
```

Refresh GradesMvc:

```text
http://localhost:5002/Grades
```

Expected behavior:

* GradesMvc still loads.
* A warning message appears.
* Student names fall back to `Student #ID`.
* The application does not crash.

Restart StudentsMvc:

```bash
docker compose start students-mvc
```

---

## Useful Docker Commands

Start all services:

```bash
docker compose up --build
```

Start all services in detached mode:

```bash
docker compose up --build -d
```

Stop all services:

```bash
docker compose down
```

Stop all services and remove database volume:

```bash
docker compose down -v
```

View logs:

```bash
docker compose logs -f
```

View StudentsMvc logs:

```bash
docker compose logs -f students-mvc
```

View GradesMvc logs:

```bash
docker compose logs -f grades-mvc
```

View SQL Server logs:

```bash
docker compose logs -f sqlserver
```

Rebuild without cache:

```bash
docker compose build --no-cache
```

---

## Troubleshooting

### Port 1433 is already in use

Another SQL Server instance may already be using port `1433`.

Check running containers:

```bash
docker ps
```

Stop the conflicting container if needed:

```bash
docker stop <container-name>
```

Then restart the application:

```bash
docker compose up --build
```

---

### GradesMvc cannot connect to StudentsMvc in Docker

Inside Docker Compose, use the service name:

```text
http://students-mvc:8080
```

Do not use:

```text
http://localhost:5001
```

Inside a container, `localhost` refers to the same container, not another service.

---

### SQL Server is not ready when apps start

The applications include migration retry logic. Check logs with:

```bash
docker compose logs -f students-mvc
docker compose logs -f grades-mvc
```

You should see messages showing database migration attempts and success.

---

## Security Notes

This project is configured for development and educational purposes.

For production:

* Do not store real database passwords in `docker-compose.yml`.
* Use secret management or environment-specific configuration.
* Do not run production with `ASPNETCORE_ENVIRONMENT=Development`.
* Use HTTPS.
* Add authentication and authorization.
* Restrict SQL Server exposure.

---

## License

This project is for educational purposes.
