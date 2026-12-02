# StudentApi



A Full Stack Student Management REST API built with **ASP.NET Core Web API, Entity Framework Core, SQL Server, Docker, and Nginx**.



## Project Overview



StudentApi is a student management backend application that provides authenticated REST APIs for managing students and classes.



The project demonstrates backend development practices, authentication and authorization, database management, automated testing, containerization, reverse proxy configuration, and CI/CD.



## Technologies Used



- C# / .NET 10

- ASP.NET Core Web API

- Entity Framework Core

- Microsoft SQL Server

- JWT Authentication

- Refresh Token Rotation

- AutoMapper

- FluentValidation

- xUnit and Moq

- Docker and Docker Compose

- Nginx Reverse Proxy

- HTTPS

- Git and GitHub

- GitHub Actions



## Architecture



```text

Client

&#x20; |

&#x20; | HTTPS

&#x20; v

Nginx Reverse Proxy

&#x20; |

&#x20; v

ASP.NET Core Web API

&#x20; |

&#x20; +-- Controllers

&#x20; +-- Services

&#x20; +-- Repositories

&#x20; +-- DTOs

&#x20; +-- Validators

&#x20; +-- Middleware

&#x20; |

&#x20; v

Entity Framework Core

&#x20; |

&#x20; v

SQL Server

```



## Main Features



### Student Management

- Create, read, update, and delete students.

- Manage student classes.

- Validate incoming request data.

- Support DTO-based API responses.



### Authentication and Authorization

- JWT-based authentication.

- Refresh token rotation.

- Refresh token revocation.

- Token reuse detection and token family revocation.

- Role-based authorization.

- Policy-based authorization.



### Application Security

- JWT configuration validation.

- Login rate limiting.

- CORS configuration.

- HTTPS and HSTS.

- Security response headers.

- Global exception handling.



### Monitoring and Reliability

- Health check endpoints.

- Readiness and liveness checks.

- Structured application logging.

- Docker health checks.



### Testing

- Unit tests using xUnit.

- Mock dependencies using Moq.



### Deployment

- Multi-stage Docker build.

- Docker Compose.

- Nginx reverse proxy.

- HTTPS configuration.

- GitHub Actions CI pipeline.



## API Endpoints



| Method | Endpoint | Description |

|---|---|---|

| POST | `/api/Auth/login` | Login |

| POST | `/api/Auth/refresh` | Refresh tokens |

| POST | `/api/Auth/logout` | Logout |

| GET | `/api/Auth/profile` | Get user profile |

| GET | `/api/Student` | Get students |

| POST | `/api/Student` | Create student |

| PUT | `/api/Student/{id}` | Update student |

| DELETE | `/api/Student/{id}` | Delete student |

| GET | `/health/live` | Liveness check |

| GET | `/health/ready` | Readiness check |



Some endpoints require JWT authentication and specific authorization policies.



## Database



The application uses SQL Server with Entity Framework Core.



Database features include:

- Code-first development.

- EF Core migrations.

- Student-Class relationship.

- Refresh token persistence.

- Idempotent migration scripts.



## Project Structure



```text

StudentApi/

â”œâ”€â”€ .github/

â”‚   â””â”€â”€ workflows/

â”œâ”€â”€ nginx/

â”œâ”€â”€ StudentApi/

â”‚   â”œâ”€â”€ Controllers/

â”‚   â”œâ”€â”€ Data/

â”‚   â”œâ”€â”€ DTO\_DataTransferObject/

â”‚   â”œâ”€â”€ Mapping/

â”‚   â”œâ”€â”€ Middleware/

â”‚   â”œâ”€â”€ Migrations/

â”‚   â”œâ”€â”€ Models/

â”‚   â”œâ”€â”€ Repositories/

â”‚   â”œâ”€â”€ Services/

â”‚   â”œâ”€â”€ Tests/

â”‚   â””â”€â”€ Validators/

â”œâ”€â”€ StudentApi.Tests/

â”œâ”€â”€ Dockerfile

â”œâ”€â”€ compose.yaml

â”œâ”€â”€ nginx.conf

â””â”€â”€ StudentApi.slnx

```



## Requirements



- .NET 10 SDK

- SQL Server

- Docker Desktop

- Git



## Running Locally



Restore dependencies:



```powershell

dotnet restore StudentApi.slnx

```



Build:



```powershell

dotnet build StudentApi.slnx

```



Run tests:



```powershell

dotnet test StudentApi.Tests/StudentApi.Tests.csproj

```



Run the API:



```powershell

dotnet run --project StudentApi/StudentApi.csproj

```



Configure the database connection string and JWT settings using local configuration or environment variables before running the application.



## Running with Docker



Configure the required environment variables and deployment secrets locally before starting the containers.



Build and start:



```powershell

docker compose up -d --build

```



Check container status:



```powershell

docker compose ps

```



Check logs:



```powershell

docker compose logs -f

```



Stop containers:



```powershell

docker compose down

```



The deployment uses Nginx as a reverse proxy and exposes HTTP/HTTPS through ports 80 and 443.



HTTPS certificate configuration must be provided locally according to the Nginx configuration.



## CI/CD



GitHub Actions automatically runs the CI workflow on pushes and pull requests targeting `master`.



The pipeline performs:



1\. Restore dependencies.

2\. Build the solution in Release configuration.

3\. Run automated tests.



## Security Notes



- Never commit `.env` files, passwords, JWT signing keys, refresh tokens, or private certificates.

- Configure production secrets through secure environment variables.

- Use HTTPS for deployed environments.

- Review database permissions before running deployment scripts.



## Project Status



The project has completed its core API development, automated testing, Docker deployment, HTTPS reverse proxy integration, and CI workflow verification.



Further improvements and deployment refinements may be added as the project evolves.
