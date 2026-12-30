# Experiment 10 - APIM, Application Gateway and Event Grid

## Aim

To demonstrate API management, subscription key validation,
rate limiting, response caching, reverse proxy routing
and event-driven blob processing.

## Technologies Used

- ASP.NET Core .NET 10
- YARP Reverse Proxy 2.3.0
- ASP.NET Core Rate Limiting
- ASP.NET Core Output Caching
- Docker
- SQL Server
- JWT Authentication
- Azure Functions Core Tools
- Azure Storage Blobs SDK 12.30.2
- Azurite

## Implementation

### API Management

- Implemented subscription key validation.
- Stored the subscription key using .NET User Secrets.
- Configured a shared rate limit of five requests
  per 30 seconds.
- Configured response caching for 60 seconds.
- Cached only non-sensitive sample catalog data.

### Application Gateway

- Implemented reverse proxy routing using YARP.
- Configured product and authentication routes.
- Forwarded requests to the containerized Product API.
- Verified JWT authentication and database-backed
  product retrieval through the gateway.

### Event-Driven Blob Processing

- Created a local blob container using Azurite.
- Uploaded a sample order file.
- Generated a simulated BlobCreated event.
- Published the event to an HTTP-triggered Azure Function.
- Verified blob existence and file metadata.
- Returned the event processing result.

## Experimental Results

| Test | Result |
|---|---|
| Valid subscription key | Successful |
| Response caching | Verified |
| Rate limit | 5 requests per 30 seconds |
| Allowed requests | 5 |
| Rate-limited requests | 3 |
| Rate limit response | HTTP 429 |
| JWT authentication | Successful |
| Reverse proxy routing | HTTP 200 |
| Product retrieved | Laptop |
| Product price | INR 45000 |
| Product stock | 10 |
| Blob upload | Successful |
| Blob size | 71 bytes |
| Event processing | HTTP 200 |
| Processing status | Processed |

## Application Endpoints

- API Gateway: http://localhost:5160
- Product API: http://localhost:8080
- Azure Function: http://localhost:7072/api/events/blob
- Azurite Blob Storage: http://localhost:10000

## Project Structure

```text
Experiment10_APIMEventGrid/
├── ApiGateway/
├── BlobEventFunctions/
├── BlobEventPublisher/
├── AzureConfiguration/
├── Outputs/
├── Screenshots/
└── README.md
```

## Execution Scope

The experiment was implemented and tested locally.

Azure API Management and Application Gateway were
represented using ASP.NET Core and YARP.

Blob storage operations were executed using Azurite.
Event Grid notification delivery was simulated using
a custom event publisher and an HTTP-triggered Function.

Actual Azure-managed services were not provisioned.
Azure configuration references are included separately.

## Conclusion

Successfully demonstrated API key validation,
rate limiting, response caching, authenticated
reverse proxy routing and event-driven blob processing
using a local development environment.