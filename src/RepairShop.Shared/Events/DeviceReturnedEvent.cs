using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record DeviceReturnedEvent(
    Guid RequestId,
    Guid ReturnId,
    DateTime DeliveredAt) : DomainEvent;
