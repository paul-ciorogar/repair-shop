using RepairShop.Repair.Entities;
using RepairShop.Repair.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Repair.EventHandlers;

public class BillingAcceptedEventHandler : IDomainEventHandler<BillingAcceptedEvent>
{
    private readonly RepairDbContext _dbContext;

    public BillingAcceptedEventHandler(RepairDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(BillingAcceptedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var record = RepairRecord.Create(domainEvent.RequestId);

        _dbContext.RepairRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
