using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Request.EventHandlers;

public class DeviceReturnedEventHandler : IDomainEventHandler<DeviceReturnedEvent>
{
    private readonly RequestDbContext _dbContext;

    public DeviceReturnedEventHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(DeviceReturnedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(r => r.Id == domainEvent.RequestId, cancellationToken);

        if (request != null)
        {
            request.MarkReturnCompleted(domainEvent.DeliveredAt);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
