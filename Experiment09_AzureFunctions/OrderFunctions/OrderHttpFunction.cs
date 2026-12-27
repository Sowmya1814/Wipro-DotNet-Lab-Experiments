using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace OrderFunctions;

public class OrderHttpFunction
{
    private readonly ILogger<OrderHttpFunction> _logger;

    public OrderHttpFunction(
        ILogger<OrderHttpFunction> logger)
    {
        _logger = logger;
    }

    [Function("ProcessOrder")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "orders")] HttpRequestData req)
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
            var invalid = req.CreateResponse(
                HttpStatusCode.BadRequest);

            await invalid.WriteAsJsonAsync(new
            {
                Message = "Invalid JSON input."
            });

            return invalid;
        }

        if (order == null ||
            string.IsNullOrWhiteSpace(order.ProductName) ||
            order.Quantity <= 0 ||
            order.UnitPrice <= 0)
        {
            var error = req.CreateResponse(
                HttpStatusCode.BadRequest);

            await error.WriteAsJsonAsync(new
            {
                Message = "Invalid order details."
            });

            return error;
        }

        decimal totalAmount =
            order.Quantity * order.UnitPrice;

        string orderId = Guid.NewGuid().ToString();

        _logger.LogInformation(
            "Order {OrderId} processed successfully.",
            orderId);

        var response = req.CreateResponse(
            HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new
        {
            OrderId = orderId,
            order.ProductName,
            order.Quantity,
            order.UnitPrice,
            TotalAmount = totalAmount,
            Status = "Processed"
        });

        return response;
    }
}

public class OrderRequest
{
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}