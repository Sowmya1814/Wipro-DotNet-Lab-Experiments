# Experiment 11 – Redis Cache and Service Bus

## Aim

To implement distributed caching using Redis and asynchronous messaging using Azure Service Bus Queue and Topic subscriptions.

## Technologies Used

- ASP.NET Core Web API (.NET 10)
- SQL Server
- Entity Framework Core
- Redis 8
- Docker Desktop
- Azure Service Bus Emulator
- Azure.Messaging.ServiceBus SDK
- JWT Authentication
- Swagger UI

## Part A – Redis Distributed Caching

Implemented the cache-aside pattern in the Product Management API.

### Features

- Redis distributed cache integration.
- Cache HIT and MISS identification using response headers.
- Direct database access using the cache bypass option.
- Five-minute cache expiration.
- Cache invalidation after product creation, update and deletion.
- JWT-based authentication and role-based authorization.

### Performance Comparison

| Parameter | Result |
|---|---|
| Requests per test | 20 |
| Without Redis Cache | 20.75 ms |
| With Redis Cache | 10.07 ms |
| Response Time Improvement | 51.48% |

The benchmark demonstrated a reduction in average API response time in the local testing environment.

## Part B – Service Bus Messaging

Implemented asynchronous messaging using the Azure Service Bus Emulator and .NET SDK.

### Queue Messaging

- Queue: product-orders
- Producer sends product order information.
- Consumer receives and completes the message.
- Successful message delivery and completion were verified.

### Topic Messaging

- Topic: product-events
- Subscription 1: inventory
- Subscription 2: notification

The publisher sends a ProductUpdated event. Both subscribers independently receive and complete the same event.

## Execution

1. Start the Redis Docker container.
2. Configure the SQL Server connection and JWT user secrets.
3. Run the Product API.
4. Test cache HIT, MISS and BYPASS requests.
5. Execute the performance benchmark.
6. Start the Service Bus Emulator and its SQL backend using the supplied configuration.
7. Run the ServiceBusDemo console application.

## Results

- Redis caching successfully integrated.
- Average response time reduced by 51.48%.
- Queue message delivery verified.
- Topic event delivery verified across two subscriptions.
- All messaging tests executed successfully.

## Evidence

The Screenshots and Outputs directories contain implementation evidence, performance results and messaging test results.

## Conclusion

Redis caching and asynchronous messaging were successfully implemented and tested using local Docker containers. The experiment demonstrates distributed caching, point-to-point messaging and publish-subscribe communication.

The implementation uses local Redis and Azure Service Bus Emulator instead of Azure-hosted services. Cloud deployment and production-level resilience testing were not performed.