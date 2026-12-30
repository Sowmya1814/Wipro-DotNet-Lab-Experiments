# Azure Configuration Reference

## 1. Azure API Management

- Create an Azure API Management instance.
- Import the Product API using its OpenAPI definition.
- Configure the backend API URL.
- Enable subscription requirements.
- Create a product and subscription.
- Configure rate limiting.
- Apply caching policies to non-sensitive GET operations.
- Test HTTP 401, 200 and 429 responses.

## 2. Azure Application Gateway

- Create an Application Gateway instance.
- Configure frontend IP and HTTP/HTTPS listeners.
- Add the Product API to the backend pool.
- Configure backend settings and health probes.
- Create path-based routing rules.
- Verify backend connectivity.

## 3. Azure Event Grid

- Create an Azure Storage account.
- Create a blob container named uploads.
- Create an Azure Function with an Event Grid trigger.
- Create an Event Grid system topic for the storage account.
- Create an event subscription.
- Select Microsoft.Storage.BlobCreated as the event type.
- Configure the Azure Function as the destination.
- Upload a file and verify Function execution.

## Execution Status

These configurations are provided as cloud references.

Actual Azure resources were not provisioned because
an Azure subscription was unavailable.

The local implementation uses ASP.NET Core, YARP,
Azurite and Azure Functions Core Tools.

The BlobCreated event is published by a custom console
application to an HTTP-triggered Function.
Native Event Grid delivery was not executed.