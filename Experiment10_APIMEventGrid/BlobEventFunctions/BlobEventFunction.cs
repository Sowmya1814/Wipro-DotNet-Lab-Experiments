using System.Net;
using System.Text.Json;
using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace BlobEventFunctions;

public class BlobEventFunction
{
    private readonly ILogger<BlobEventFunction> _logger;

    public BlobEventFunction(
        ILogger<BlobEventFunction> logger)
    {
        _logger = logger;
    }

    [Function("ProcessBlobEvent")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "events/blob")]
        HttpRequestData request)
    {
        BlobCreatedEvent? blobEvent;

        try
        {
            blobEvent =
                await JsonSerializer.DeserializeAsync<BlobCreatedEvent>(
                    request.Body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
        }
        catch (JsonException)
        {
            var invalid = request.CreateResponse(
                HttpStatusCode.BadRequest);

            await invalid.WriteAsJsonAsync(new
            {
                message = "Invalid event JSON"
            });

            return invalid;
        }

        if (blobEvent == null ||
            blobEvent.EventType != "Microsoft.Storage.BlobCreated" ||
            blobEvent.Data == null ||
            blobEvent.Data.ContainerName != "uploads" ||
            string.IsNullOrWhiteSpace(blobEvent.Data.BlobName))
        {
            var invalid = request.CreateResponse(
                HttpStatusCode.BadRequest);

            await invalid.WriteAsJsonAsync(new
            {
                message = "Invalid BlobCreated event"
            });

            return invalid;
        }

        var connectionString =
            Environment.GetEnvironmentVariable(
                "AzureWebJobsStorage")
            ?? throw new InvalidOperationException(
                "Storage configuration missing");

        var service = new BlobServiceClient(connectionString);

        var container = service.GetBlobContainerClient(
            blobEvent.Data.ContainerName);

        var blob = container.GetBlobClient(
            blobEvent.Data.BlobName);

        if (!(await blob.ExistsAsync()).Value)
        {
            var notFound = request.CreateResponse(
                HttpStatusCode.NotFound);

            await notFound.WriteAsJsonAsync(new
            {
                message = "Blob not found"
            });

            return notFound;
        }

        var properties = await blob.GetPropertiesAsync();

        _logger.LogInformation(
            "BlobCreated event processed. File: {BlobName}, Size: {Size}",
            blob.Name,
            properties.Value.ContentLength);

        var response = request.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new
        {
            eventId = blobEvent.Id,
            eventType = blobEvent.EventType,
            container = container.Name,
            blobName = blob.Name,
            sizeInBytes = properties.Value.ContentLength,
            status = "Processed",
            processedAt = DateTime.UtcNow
        });

        return response;
    }
}

public class BlobCreatedEvent
{
    public string Id { get; set; } = "";
    public string EventType { get; set; } = "";
    public BlobEventData? Data { get; set; }
}

public class BlobEventData
{
    public string ContainerName { get; set; } = "";
    public string BlobName { get; set; } = "";
}