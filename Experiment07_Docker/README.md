# Experiment 07 – Docker Containerization

## Aim

To containerize an ASP.NET Core Web API using a multi-stage Dockerfile, execute the application locally and demonstrate container image tagging for Azure Container Registry.

## Technologies Used

- Docker Desktop
- ASP.NET Core Web API (.NET 10)
- SQL Server 2022
- Entity Framework Core
- JWT Authentication
- Swagger UI
- PowerShell

## Implementation

- Reused the Product Management API developed in Experiment 06.
- Created a multi-stage Dockerfile using .NET SDK and ASP.NET Core runtime images.
- Configured .dockerignore to exclude unnecessary files.
- Built the Docker image successfully.
- Configured the application container to run as a non-root user.
- Created a private Docker network for container communication.
- Configured a persistent Docker volume for SQL Server.
- Generated and applied Entity Framework Core database migrations.
- Configured database connectivity and JWT settings through environment variables.
- Executed the containerized API and tested authentication and product operations using Swagger.
- Demonstrated version-based and registry-format image tagging.

## Docker Architecture

| Component | Configuration |
|---|---|
| Application image | productapi:v1 |
| Application container | productapi-app |
| Database container | productapi-sql |
| Database | SecureProductDB |
| Network | productapi-network |
| Volume | productapi-sql-data |
| Application port | 8080 |
| Database port | 1433 (internal) |

## Docker Commands

```bash
docker build -t productapi:v1 .
docker images
docker ps
docker network ls
docker volume ls
docker logs productapi-app
docker tag productapi:v1 productapi:latest
docker tag productapi:v1 productapi:1.0.0
docker tag productapi:v1 labdemo.azurecr.io/productapi:v1
```

## Results

- Multi-stage Docker build completed successfully.
- Build duration: approximately 345 seconds.
- Application image disk usage: 456 MB.
- SQL Server and ProductAPI containers started successfully.
- Products and EF migration history tables were created.
- JWT authentication and product API operations were tested locally.

## Azure Container Registry

Registry-format image tagging was demonstrated locally. Actual Azure Container Registry creation, authentication and image push were not performed because an Azure subscription was unavailable.

## Security Considerations

The application is exposed only through the local host interface. Database connectivity uses a private Docker network.

Development accounts, local HTTP access, SQL Server administrator credentials and environment-based secrets are used for laboratory demonstration only.

Data Protection key persistence and encryption warnings were observed. Production deployment requires secure secret storage, HTTPS, restricted database permissions and appropriate key management.

## Screenshots

1. Docker Image Build
2. SQL Server Container
3. Running Containers
4. Containerized API Test
5. Docker Image Tagging

## Conclusion

The ASP.NET Core Web API was successfully containerized using a multi-stage Dockerfile and executed locally with a SQL Server container. Docker networking, persistent storage, database connectivity and image tagging were demonstrated successfully.