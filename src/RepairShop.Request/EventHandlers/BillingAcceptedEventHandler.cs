using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Request.EventHandlers;

public class BillingAcceptedEventHandler : IDomainEventHandler<BillingAcceptedEvent>
{
    private readonly RequestDbContext _dbContext;

    public BillingAcceptedEventHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(BillingAcceptedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(r => r.Id == domainEvent.RequestId, cancellationToken);

        if (request != null)
        {
            request.MarkBillingAccepted(domainEvent.AcceptedAt);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
