# Experiment 08 - Container Deployment

## Aim

To demonstrate container deployment, Kubernetes
orchestration, LoadBalancer services and replica scaling,
and study Azure container hosting platforms.

## Technologies Used

- ASP.NET Core Web API
- Docker Desktop
- Kubernetes v1.36.1
- kubectl
- YAML
- Azure App Service
- Azure Container Instances
- Azure Kubernetes Service

## Implementation

1. Reused the Product API Docker image from Experiment 07.
2. Verified standalone Docker container deployment.
3. Configured a local Kubernetes cluster using Docker Desktop.
4. Created a dedicated namespace named lab08.
5. Configured a Kubernetes Secret for the JWT signing key.
6. Deployed two Product API replicas using a Deployment manifest.
7. Exposed the application using a LoadBalancer Service.
8. Verified application availability using Swagger.
9. Scaled the deployment from two to three replicas.
10. Prepared Azure deployment references and platform comparison.

## Results

| Test | Result |
|---|---|
| Standalone Docker deployment | Successful |
| Kubernetes node | Ready |
| Initial replicas | 2/2 |
| LoadBalancer | Successful |
| HTTP status | 200 OK |
| Scaled replicas | 3/3 |
| Pod restarts | 0 |
| HTTP status after scaling | 200 OK |

## Application URLs

- Standalone Docker: http://localhost:8080/swagger/index.html
- Kubernetes: http://localhost:8081/swagger/index.html

## Project Structure

```text
Experiment08_ContainerDeployment/
├── AzureDeployment/
├── Kubernetes/
│   ├── deployment.yaml
│   └── service.yaml
├── Outputs/
├── Screenshots/
├── Deployment_Comparison.md
└── README.md
```

## Execution Scope

Docker and Kubernetes deployment were executed locally.
Swagger availability and manual replica scaling were verified.

Database connectivity and authenticated CRUD operations
were not tested in the Kubernetes deployment.

Azure App Service, ACI, AKS and ACR deployment commands
are provided as references. Actual cloud deployment was
not performed because an Azure subscription was unavailable.

## Conclusion

Successfully demonstrated local container deployment,
Kubernetes orchestration, LoadBalancer service exposure
and horizontal replica scaling.