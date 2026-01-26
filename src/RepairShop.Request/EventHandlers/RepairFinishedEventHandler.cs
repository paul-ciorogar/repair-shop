using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Request.EventHandlers;

public class RepairFinishedEventHandler : IDomainEventHandler<RepairFinishedEvent>
{
    private readonly RequestDbContext _dbContext;

    public RepairFinishedEventHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(RepairFinishedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(r => r.Id == domainEvent.RequestId, cancellationToken);

        if (request != null)
        {
            request.MarkRepairCompleted(domainEvent.CompletedAt);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
