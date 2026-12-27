using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace OrderFunctions;

public class OrderDurableFunctions
{
    // HTTP Starter
    [Function("StartOrderWorkflow")]
    public static async Task<HttpResponseData> StartWorkflow(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "orders/workflow")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        OrderRequest? order;

        try
        {
            order = await JsonSerializer
                .DeserializeAsync<OrderRequest>(
                    req.Body,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
        }
        catch (JsonException)
        {
            return req.CreateResponse(HttpStatusCode.BadRequest);
        }

        if (order is null)
        {
            return req.CreateResponse(HttpStatusCode.BadRequest);
        }

        string instanceId =
            await client.ScheduleNewOrchestrationInstanceAsync(
                nameof(OrderOrchestrator), order);

        return await client.CreateCheckStatusResponseAsync(
            req, instanceId);
    }

    // Durable Orchestrator
    [Function(nameof(OrderOrchestrator))]
    public static async Task<string> OrderOrchestrator(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var order = context.GetInput<OrderRequest>()!;

        bool isValid = await context.CallActivityAsync<bool>(
            nameof(ValidateOrder), order);

        if (!isValid)
        {
            return "Order rejected: Invalid order details.";
        }

        string paymentResult =
            await context.CallActivityAsync<string>(
                nameof(ProcessPayment), order);

        string confirmation =
            await context.CallActivityAsync<string>(
                nameof(SendConfirmation), paymentResult);

        return confirmation;
    }

    // Activity 1
    [Function(nameof(ValidateOrder))]
    public static bool ValidateOrder(
        [ActivityTrigger] OrderRequest order,
        FunctionContext context)
    {
        var logger = context.GetLogger("ValidateOrder");

        bool isValid =
            !string.IsNullOrWhiteSpace(order.ProductName) &&
            order.Quantity > 0 &&
            order.UnitPrice > 0;

        logger.LogInformation(
            "STEP 1 - Order validation: {Result}",
            isValid ? "SUCCESS" : "FAILED");

        return isValid;
    }

    // Activity 2
    [Function(nameof(ProcessPayment))]
    public static string ProcessPayment(
        [ActivityTrigger] OrderRequest order,
        FunctionContext context)
    {
        var logger = context.GetLogger("ProcessPayment");

        decimal amount = order.Quantity * order.UnitPrice;

        string result =
            $"Simulated payment successful for " +
            $"{order.ProductName}. Amount: INR {amount:F2}";

        logger.LogInformation(
            "STEP 2 - {Result}", result);

        return result;
    }

    // Activity 3
    [Function(nameof(SendConfirmation))]
    public static string SendConfirmation(
        [ActivityTrigger] string paymentResult,
        FunctionContext context)
    {
        var logger = context.GetLogger("SendConfirmation");

        string confirmation =
            $"Order completed successfully. {paymentResult}. " +
            "Confirmation generated.";

        logger.LogInformation(
            "STEP 3 - {Confirmation}", confirmation);

        return confirmation;
    }
}