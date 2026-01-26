using Microsoft.EntityFrameworkCore;
using RepairShop.Repair.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Repair.Commands;

public record CompleteRepairCommand(Guid RepairId, string? RepairNotes);

public class CompleteRepairCommandHandler
{
    private readonly RepairDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public CompleteRepairCommandHandler(RepairDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result> HandleAsync(CompleteRepairCommand command, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.RepairRecords
            .FirstOrDefaultAsync(r => r.Id == command.RepairId, cancellationToken);

        if (record == null)
        {
            return Result.Failure("Repair record not found");
        }

        record.Complete(command.RepairNotes);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new RepairFinishedEvent(
            record.RequestId,
            record.Id,
            record.RepairNotes,
            record.CompletedAt!.Value), cancellationToken);

        return Result.Success();
    }
}
