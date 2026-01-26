using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record RequestCreatedEvent(
    Guid RequestId,
    string ClientName,
    string ClientEmail,
    string DeviceTypeName,
    string DeviceModel) : DomainEvent;
