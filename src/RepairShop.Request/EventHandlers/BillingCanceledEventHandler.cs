using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Request.EventHandlers;

public class BillingCanceledEventHandler : IDomainEventHandler<BillingCanceledEvent>
{
    private readonly RequestDbContext _dbContext;

    public BillingCanceledEventHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(BillingCanceledEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(r => r.Id == domainEvent.RequestId, cancellationToken);

        if (request != null)
        {
            request.MarkBillingCanceled(domainEvent.CanceledAt);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
