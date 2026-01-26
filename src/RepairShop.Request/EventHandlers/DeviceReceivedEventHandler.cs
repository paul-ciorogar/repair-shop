using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Request.EventHandlers;

public class DeviceReceivedEventHandler : IDomainEventHandler<DeviceReceivedEvent>
{
    private readonly RequestDbContext _dbContext;

    public DeviceReceivedEventHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task HandleAsync(DeviceReceivedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var request = await _dbContext.Requests
            .FirstOrDefaultAsync(r => r.Id == domainEvent.RequestId, cancellationToken);

        if (request != null)
        {
            request.MarkReceptionCompleted(domainEvent.ReceivedAt);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
