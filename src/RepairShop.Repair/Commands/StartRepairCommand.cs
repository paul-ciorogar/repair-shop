using Microsoft.EntityFrameworkCore;
using RepairShop.Repair.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Repair.Commands;

public record StartRepairCommand(Guid RepairId);

public class StartRepairCommandHandler
{
    private readonly RepairDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public StartRepairCommandHandler(RepairDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result> HandleAsync(StartRepairCommand command, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.RepairRecords
            .FirstOrDefaultAsync(r => r.Id == command.RepairId, cancellationToken);

        if (record == null)
        {
            return Result.Failure("Repair record not found");
        }

        record.Start();
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new RepairStartedEvent(
            record.RequestId,
            record.Id,
            record.StartedAt!.Value), cancellationToken);

        return Result.Success();
    }
}
