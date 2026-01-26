using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record BillingAcceptedEvent(
    Guid RequestId,
    Guid BillingId,
    DateTime AcceptedAt) : DomainEvent;
