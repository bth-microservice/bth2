namespace BuildingBlocks.Messaging.Events;

public record OrderStatusChangedIntegrationEvent : IntegrationEvent
{
    public Guid OrderId { get; init; }
    public string OrderName { get; init; } = default!;
    public Guid CustomerId { get; init; }
    public string OldStatus { get; init; } = default!;
    public string NewStatus { get; init; } = default!;
}
