using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Request.EventHandlers;

public class InvestigationCompletedEventHandler : IDomainEventHandler<InvestigationCompletedEvent>
{
    private readonly RequestDbContext _dbContext;

    public InvestigationCompletedEventHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(InvestigationCompletedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(r => r.Id == domainEvent.RequestId, cancellationToken);

        if (request != null)
        {
            request.MarkInvestigationCompleted(domainEvent.InvestigatedAt);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
