using BuildingBlocks.Messaging.Events;
using MassTransit;

namespace Basket.API.Basket.EventHandlers.Integration;

public class OrderStatusChangedIntegrationEventHandler
    (ILogger<OrderStatusChangedIntegrationEventHandler> logger)
    : IConsumer<OrderStatusChangedIntegrationEvent>
{
    public Task Consume(ConsumeContext<OrderStatusChangedIntegrationEvent> context)
    {
        logger.LogInformation(
            "Integration Event handled: {IntegrationEvent}, OrderId: {OrderId}, Status: {OldStatus} -> {NewStatus}",
            context.Message.GetType().Name,
            context.Message.OrderId,
            context.Message.OldStatus,
            context.Message.NewStatus);

        return Task.CompletedTask;
    }
}
