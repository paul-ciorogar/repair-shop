using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record RepairStartedEvent(
    Guid RequestId,
    Guid RepairId,
    DateTime StartedAt) : DomainEvent;
