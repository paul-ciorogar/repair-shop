using Microsoft.EntityFrameworkCore;
using RepairShop.Return.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Return.Commands;

public record CompleteReturnCommand(Guid ReturnId);

public class CompleteReturnCommandHandler
{
    private readonly ReturnDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public CompleteReturnCommandHandler(ReturnDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result> HandleAsync(CompleteReturnCommand command, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.ReturnRecords
            .FirstOrDefaultAsync(r => r.Id == command.ReturnId, cancellationToken);

        if (record == null)
        {
            return Result.Failure("Return record not found");
        }

        record.Complete();
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new DeviceReturnedEvent(
            record.RequestId,
            record.Id,
            record.DeliveredAt!.Value), cancellationToken);

        return Result.Success();
    }
}
