using BuildingBlocks.Messaging.Events;
using MassTransit;

namespace Ordering.Application.Orders.EventHandlers.Domain;

public class OrderStatusChangedEventHandler
    (IPublishEndpoint publishEndpoint, ILogger<OrderStatusChangedEventHandler> logger)
    : INotificationHandler<OrderStatusChangedEvent>
{
    public async Task Handle(OrderStatusChangedEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Domain Event handled: {DomainEvent}, OrderId: {OrderId}, Status: {OldStatus} -> {NewStatus}",
            domainEvent.GetType().Name,
            domainEvent.Order.Id.Value,
            domainEvent.OldStatus,
            domainEvent.NewStatus);

        var integrationEvent = new OrderStatusChangedIntegrationEvent
        {
            OrderId = domainEvent.Order.Id.Value,
            OrderName = domainEvent.Order.OrderName.Value,
            CustomerId = domainEvent.Order.CustomerId.Value,
            OldStatus = domainEvent.OldStatus.ToString(),
            NewStatus = domainEvent.NewStatus.ToString()
        };

        await publishEndpoint.Publish(integrationEvent, cancellationToken);
    }
}
