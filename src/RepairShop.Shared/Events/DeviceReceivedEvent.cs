using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record DeviceReceivedEvent(
    Guid RequestId,
    DateTime ReceivedAt) : DomainEvent;
