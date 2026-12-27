using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace OrderFunctions;

public class BatchOrderFunctions
{
    // HTTP Starter
    [Function("StartBatchOrders")]
    public static async Task<HttpResponseData> StartBatch(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "orders/batch")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        List<OrderRequest>? orders;

        try
        {
            orders = await JsonSerializer
                .DeserializeAsync<List<OrderRequest>>(
                    req.Body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
        }
        catch (JsonException)
        {
            return req.CreateResponse(
                HttpStatusCode.BadRequest);
        }

        if (orders == null || orders.Count == 0 ||
            orders.Count > 100 ||
            orders.Any(order =>
                order == null ||
                string.IsNullOrWhiteSpace(order.ProductName) ||
                order.Quantity <= 0 ||
                order.UnitPrice <= 0))
        {
            return req.CreateResponse(
                HttpStatusCode.BadRequest);
        }

        string instanceId =
            await client.ScheduleNewOrchestrationInstanceAsync(
                nameof(BatchOrderOrchestrator), orders);

        return await client.CreateCheckStatusResponseAsync(
            req, instanceId);
    }

    // Fan-out / Fan-in Orchestrator
    [Function(nameof(BatchOrderOrchestrator))]
    public static async Task<BatchOrderResult> BatchOrderOrchestrator(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var orders = context.GetInput<List<OrderRequest>>()!;

        // Fan-out: Schedule multiple activities
        var tasks = orders.Select(order =>
            context.CallActivityAsync<ProcessedOrder>(
                nameof(ProcessBatchOrder), order))
            .ToArray();

        // Fan-in: Wait for all activities
        ProcessedOrder[] results =
            await Task.WhenAll(tasks);

        return new BatchOrderResult
        {
            TotalOrders = results.Length,
            SuccessfulOrders = results.Count(
                order => order.Status == "Processed"),
            TotalRevenue = results.Sum(
                order => order.TotalAmount),
            Status = "Batch processing completed",
            Orders = results
        };
    }

    // Individual Order Activity
    [Function(nameof(ProcessBatchOrder))]
    public static async Task<ProcessedOrder> ProcessBatchOrder(
        [ActivityTrigger] OrderRequest order,
        FunctionContext context)
    {
        var logger = context.GetLogger("ProcessBatchOrder");

        logger.LogInformation(
            "Processing order: {Product}",
            order.ProductName);

        // Simulate processing delay
        await Task.Delay(2000);

        decimal total = order.Quantity * order.UnitPrice;

        logger.LogInformation(
            "Completed: {Product}, Amount: {Amount}",
            order.ProductName, total);

        return new ProcessedOrder
        {
            ProductName = order.ProductName,
            Quantity = order.Quantity,
            TotalAmount = total,
            Status = "Processed"
        };
    }
}

public class ProcessedOrder
{
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "";
}

public class BatchOrderResult
{
    public int TotalOrders { get; set; }
    public int SuccessfulOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public string Status { get; set; } = "";
    public ProcessedOrder[] Orders { get; set; } =
        Array.Empty<ProcessedOrder>();
}