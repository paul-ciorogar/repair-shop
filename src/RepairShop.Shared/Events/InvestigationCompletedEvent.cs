using RepairShop.Shared.EventBus;

namespace RepairShop.Shared.Events;

public sealed record InvestigationCompletedEvent(
    Guid RequestId,
    string DiagnosticResults,
    DateTime InvestigatedAt) : DomainEvent;
