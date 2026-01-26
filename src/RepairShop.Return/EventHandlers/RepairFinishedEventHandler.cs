using RepairShop.Return.Entities;
using RepairShop.Return.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Return.EventHandlers;

public class RepairFinishedEventHandler : IDomainEventHandler<RepairFinishedEvent>
{
    private readonly ReturnDbContext _dbContext;

    public RepairFinishedEventHandler(ReturnDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(RepairFinishedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var record = ReturnRecord.Create(domainEvent.RequestId);

        _dbContext.ReturnRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
