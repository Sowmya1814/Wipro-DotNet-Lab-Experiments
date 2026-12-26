# Experiment 06 – Secure ASP.NET Core Web API

## Aim

To develop a secure Product Management REST API using ASP.NET Core, Entity Framework Core, SQL Server, JWT authentication and role-based authorization.

## Technologies Used

- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- Swagger UI
- Visual Studio Code

## Features Implemented

- Product CRUD operations
- Repository pattern and dependency injection
- DTO-based input validation
- Custom request logging middleware
- Global exception handling middleware
- JWT authentication with token expiration
- Role-based authorization
- Parameterized database queries
- HTTPS and restricted CORS configuration
- Security response headers
- Local secret management using .NET User Secrets
- Dependency vulnerability scanning

## Role-Based Permissions

| Operation | Admin | Manager | User |
|---|---|---|---|
| Read | Yes | Yes | Yes |
| Create | Yes | Yes | No |
| Update | Yes | Yes | No |
| Delete | Yes | No | No |

## API Endpoints

| Method | Endpoint |
|---|---|
| POST | /api/Auth/login |
| GET | /api/Products |
| GET | /api/Products/{id} |
| POST | /api/Products |
| PUT | /api/Products/{id} |
| DELETE | /api/Products/{id} |

## Setup Instructions

1. Navigate to the ProductAPI directory.
2. Restore NuGet packages using `dotnet restore`.
3. Configure the SQL Server connection string.
4. Initialize .NET User Secrets.
5. Configure Jwt:Key using a randomly generated Base64-encoded signing key of at least 32 bytes.
6. Configure DemoUsers:Admin, DemoUsers:Manager and DemoUsers:User passwords using User Secrets.
7. Execute `dotnet ef database update`.
8. Trust the development HTTPS certificate using `dotnet dev-certs https --trust`.
9. Run the application using `dotnet run --launch-profile https`.
10. Open the Swagger UI.

## Security Testing

- Product CRUD operations
- Invalid input rejection
- JWT authentication
- Unauthorized access rejection
- Role-based access restrictions
- Request logging and execution time
- Global exception handling
- NuGet dependency vulnerability scanning

## Dependency Security Fixes

Microsoft.Bcl.Cryptography was upgraded from 10.0.2 to 10.0.16.

System.Security.Cryptography.Pkcs was upgraded from 9.0.11 to 10.0.16.

The dependency scan reported no known vulnerable packages according to the configured NuGet sources.

## Evidence

- 01_Product_CRUD_Operations.png
- 02_Input_Validation.png
- 03_JWT_Authentication.png
- 04_Role_Based_Authorization.png
- 05_Custom_Middleware.png
- 06_Global_Exception_Handling.png

Build and dependency scan outputs are available in the Outputs directory.

## Security Considerations

The authentication system uses development-only demonstration accounts. Production deployment requires persistent identity management, password hashing, rate limiting and production-grade secret storage.

Dedicated XSS, CSRF and CORS security tests were not performed.

## Conclusion

A Product Management REST API was developed with database integration, authentication, role-based authorization, input validation and custom middleware. Dependency vulnerabilities identified during development were addressed and rescanned.