namespace Ordering.Domain.Events;

public record OrderStatusChangedEvent(Order Order, OrderStatus OldStatus, OrderStatus NewStatus) : IDomainEvent;
