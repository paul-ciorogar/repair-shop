using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record RepairFinishedEvent(
    Guid RequestId,
    Guid RepairId,
    string? RepairNotes,
    DateTime CompletedAt) : DomainEvent;
