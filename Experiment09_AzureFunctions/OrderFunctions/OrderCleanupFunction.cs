using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace OrderFunctions;

public class OrderCleanupFunction
{
    private readonly ILogger<OrderCleanupFunction> _logger;

    private static readonly List<PendingOrder> Orders = new()
    {
        new PendingOrder("ORD101", DateTime.UtcNow.AddHours(-48)),
        new PendingOrder("ORD102", DateTime.UtcNow.AddHours(-30)),
        new PendingOrder("ORD103", DateTime.UtcNow.AddHours(-2)),
        new PendingOrder("ORD104", DateTime.UtcNow.AddHours(-1))
    };

    public OrderCleanupFunction(
        ILogger<OrderCleanupFunction> logger)
    {
        _logger = logger;
    }

    [Function("OrderCleanup")]
    public void Run(
        [TimerTrigger("*/30 * * * * *")] TimerInfo timer)
    {
        _logger.LogInformation(
            "===== ORDER CLEANUP STARTED =====");

        _logger.LogInformation(
            "Execution Time: {Time}", DateTime.UtcNow);

        DateTime expirationTime =
            DateTime.UtcNow.AddHours(-24);

        int beforeCleanup = Orders.Count;

        var expiredOrders = Orders
            .Where(order => order.CreatedAt < expirationTime)
            .ToList();

        foreach (var order in expiredOrders)
        {
            _logger.LogInformation(
                "Removing expired order: {OrderId}",
                order.OrderId);

            Orders.Remove(order);
        }

        _logger.LogInformation(
            "Orders before cleanup: {Count}",
            beforeCleanup);

        _logger.LogInformation(
            "Expired orders removed: {Count}",
            expiredOrders.Count);

        _logger.LogInformation(
            "Remaining orders: {Count}",
            Orders.Count);

        _logger.LogInformation(
            "===== CLEANUP COMPLETED =====");

        if (timer.ScheduleStatus is not null)
        {
            _logger.LogInformation(
                "Next execution: {Next}",
                timer.ScheduleStatus.Next);
        }
    }
}

public record PendingOrder(
    string OrderId,
    DateTime CreatedAt);