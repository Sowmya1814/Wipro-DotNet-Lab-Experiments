# Container Deployment Platform Comparison

| Feature | App Service | ACI | AKS |
|---|---|---|---|
| Service Type | Managed PaaS | Managed containers | Managed Kubernetes |
| Management | Low | Low | Higher |
| Scaling | Manual / Autoscale | Manual or external orchestration | Manual / HPA / Cluster Autoscaler |
| Cost Model | App Service plan | CPU and memory usage duration | Nodes and associated resources |
| Load Balancing | Built-in | External configuration for multiple instances | Kubernetes Services |
| Deployment Complexity | Low | Low | Higher |
| Best Use Case | Web applications and APIs | Short-lived container workloads | Large microservice applications |
| Infrastructure Control | Limited | Limited | High |

## Local Experimental Results

- Standalone Docker deployment: Successful
- Kubernetes cluster: Ready
- Initial replicas: 2
- Scaled replicas: 3
- LoadBalancer service: Successful
- HTTP response before scaling: 200
- HTTP response after scaling: 200
- Pod restarts: 0

## Conclusion

App Service simplifies web application hosting.
ACI provides lightweight container execution.
AKS provides advanced orchestration, scaling and
management capabilities.

Local Kubernetes demonstrated deployment,
service exposure and horizontal replica scaling.