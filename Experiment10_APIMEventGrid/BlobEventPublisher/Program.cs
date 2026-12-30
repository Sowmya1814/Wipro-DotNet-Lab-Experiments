using Azure.Storage.Blobs;
using System.Net.Http.Json;

var service = new BlobServiceClient(
    "UseDevelopmentStorage=true");

var container = service.GetBlobContainerClient("uploads");

await container.CreateIfNotExistsAsync();

var blobName = $"order-{Guid.NewGuid():N}.txt";

var content = """
Order ID: ORD101
Product: Laptop
Quantity: 2
Total Amount: INR 90000
""";

var blob = container.GetBlobClient(blobName);

await blob.UploadAsync(
    BinaryData.FromString(content),
    overwrite: false);

Console.WriteLine("BLOB UPLOAD SUCCESSFUL");
Console.WriteLine($"Container: {container.Name}");
Console.WriteLine($"Blob Name: {blobName}");
Console.WriteLine($"Blob URL: {blob.Uri}");

var blobEvent = new
{
    id = Guid.NewGuid().ToString(),
    eventType = "Microsoft.Storage.BlobCreated",
    subject = $"/blobServices/default/containers/uploads/blobs/{blobName}",
    eventTime = DateTime.UtcNow,
    dataVersion = "1.0",
    data = new
    {
        containerName = container.Name,
        blobName = blobName,
        url = blob.Uri.ToString()
    }
};

Console.WriteLine("\nPUBLISHING BLOB CREATED EVENT");
Console.WriteLine($"Event ID: {blobEvent.id}");
Console.WriteLine($"Event Type: {blobEvent.eventType}");

using var client = new HttpClient();

var response = await client.PostAsJsonAsync(
    "http://localhost:7072/api/events/blob",
    blobEvent);

var result = await response.Content.ReadAsStringAsync();

Console.WriteLine($"\nFunction Response: HTTP {(int)response.StatusCode}");
Console.WriteLine(result);

response.EnsureSuccessStatusCode();

Console.WriteLine("\nEVENT PROCESSING SUCCESSFUL");