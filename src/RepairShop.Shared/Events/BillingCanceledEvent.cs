using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record BillingCanceledEvent(
    Guid RequestId,
    Guid BillingId,
    DateTime CanceledAt) : DomainEvent;
