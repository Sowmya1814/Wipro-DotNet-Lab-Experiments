using Azure.Messaging.ServiceBus;
using System.Text.Json;

const string connectionString =
    "Endpoint=sb://localhost;" +
    "SharedAccessKeyName=RootManageSharedAccessKey;" +
    "SharedAccessKey=SAS_KEY_VALUE;" +
    "UseDevelopmentEmulator=true;";

await using var client =
    new ServiceBusClient(connectionString);

// PART 1: QUEUE MESSAGING
Console.WriteLine("================================");
Console.WriteLine("SERVICE BUS QUEUE DEMONSTRATION");
Console.WriteLine("================================");

await using var queueSender =
    client.CreateSender("product-orders");

await using var queueReceiver =
    client.CreateReceiver("product-orders");

var order = new
{
    OrderId = Guid.NewGuid().ToString(),
    Product = "Laptop",
    Quantity = 2,
    Amount = 90000
};

string orderJson = JsonSerializer.Serialize(order);

var orderMessage = new ServiceBusMessage(orderJson)
{
    ContentType = "application/json",
    MessageId = order.OrderId
};

await queueSender.SendMessageAsync(orderMessage);

Console.WriteLine("\n[QUEUE PRODUCER]");
Console.WriteLine($"Message sent: {orderJson}");

var receivedOrder =
    await queueReceiver.ReceiveMessageAsync(
        TimeSpan.FromSeconds(15));

if (receivedOrder is null)
{
    Console.WriteLine("Queue message not received.");
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine("\n[QUEUE CONSUMER]");
Console.WriteLine($"Message received: {receivedOrder.Body}");

await queueReceiver.CompleteMessageAsync(receivedOrder);

Console.WriteLine("Message completed successfully.");

// PART 2: TOPIC MESSAGING
Console.WriteLine("\n================================");
Console.WriteLine("SERVICE BUS TOPIC DEMONSTRATION");
Console.WriteLine("================================");

await using var topicSender =
    client.CreateSender("product-events");

await using var inventoryReceiver =
    client.CreateReceiver(
        "product-events", "inventory");

await using var notificationReceiver =
    client.CreateReceiver(
        "product-events", "notification");

var productEvent = new
{
    EventId = Guid.NewGuid().ToString(),
    EventType = "ProductUpdated",
    ProductId = 101,
    ProductName = "Laptop",
    Stock = 25
};

string eventJson =
    JsonSerializer.Serialize(productEvent);

var eventMessage = new ServiceBusMessage(eventJson)
{
    ContentType = "application/json",
    MessageId = productEvent.EventId
};

await topicSender.SendMessageAsync(eventMessage);

Console.WriteLine("\n[TOPIC PUBLISHER]");
Console.WriteLine($"Event published: {eventJson}");

bool inventoryReceived =
    await ReceiveEventAsync(
        inventoryReceiver, "INVENTORY");

bool notificationReceived =
    await ReceiveEventAsync(
        notificationReceiver, "NOTIFICATION");

if (inventoryReceived && notificationReceived)
{
    Console.WriteLine("\n================================");
    Console.WriteLine("ALL MESSAGING TESTS SUCCESSFUL");
    Console.WriteLine("================================");
}
else
{
    Console.WriteLine("\nTopic messaging test failed.");
    Environment.ExitCode = 1;
}

static async Task<bool> ReceiveEventAsync(
    ServiceBusReceiver receiver,
    string subscriberName)
{
    var message = await receiver.ReceiveMessageAsync(
        TimeSpan.FromSeconds(15));

    Console.WriteLine($"\n[{subscriberName} SUBSCRIBER]");

    if (message is null)
    {
        Console.WriteLine("No message received.");
        return false;
    }

    Console.WriteLine($"Event received: {message.Body}");

    await receiver.CompleteMessageAsync(message);

    Console.WriteLine("Event completed successfully.");

    return true;
}