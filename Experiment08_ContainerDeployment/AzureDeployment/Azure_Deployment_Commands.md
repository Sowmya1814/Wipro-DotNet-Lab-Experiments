# Azure Container Deployment

## Prerequisites

- Active Azure subscription
- Azure CLI
- Azure Container Registry (ACR)
- Product API container image
- Appropriate Azure permissions

## 1. Azure Container Registry

```bash
az login

az group create --name lab08-rg --location centralindia

az acr create --resource-group lab08-rg \
  --name <unique-acr-name> --sku Basic

az acr login --name <unique-acr-name>

docker tag productapi:v1 <unique-acr-name>.azurecr.io/productapi:v1

docker push <unique-acr-name>.azurecr.io/productapi:v1
```

## 2. Azure App Service

```bash
az appservice plan create \
  --name lab08-plan \
  --resource-group lab08-rg \
  --is-linux --sku B1

az webapp create \
  --resource-group lab08-rg \
  --plan lab08-plan \
  --name <unique-app-name> \
  --container-image-name <unique-acr-name>.azurecr.io/productapi:v1
```

Configure managed identity, ACR pull permissions,
application port 8080 and secure application settings.

## 3. Azure Container Instances (ACI)

```bash
az container create \
  --resource-group lab08-rg \
  --name productapi-aci \
  --image <unique-acr-name>.azurecr.io/productapi:v1 \
  --os-type Linux \
  --cpu 1 \
  --memory 1.5 \
  --ports 8080 \
  --ip-address Public
```

Configure registry authentication and secure environment
variables before deploying. Restrict public access as needed.

## 4. Azure Kubernetes Service (AKS)

```bash
az aks create \
  --resource-group lab08-rg \
  --name lab08-aks \
  --node-count 1 \
  --attach-acr <unique-acr-name> \
  --generate-ssh-keys

az aks get-credentials \
  --resource-group lab08-rg \
  --name lab08-aks
```

Update the Kubernetes deployment manifest:

- Replace the local image with the ACR image.
- Change imagePullPolicy to IfNotPresent.
- Create the lab08 namespace and required secrets.
- Configure database connectivity.
- Disable development-only features for production.
- Configure appropriate health endpoints and HTTPS.

Apply the updated deployment and service manifests.

## Execution Status

These commands are cloud deployment references and
require additional configuration before execution.

Actual Azure deployment was not performed because
an Azure subscription was unavailable.

Local Docker and Kubernetes deployment, LoadBalancer
access and replica scaling were successfully verified.