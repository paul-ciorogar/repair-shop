using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record BillingGeneratedEvent(
    Guid RequestId,
    Guid BillingId,
    decimal TotalCost,
    DateTime GeneratedAt) : DomainEvent;
