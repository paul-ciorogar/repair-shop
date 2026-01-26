using RepairShop.Reception.Entities;
using RepairShop.Reception.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Reception.Commands;

public record CompleteReceptionCommand(Guid RequestId);

public class CompleteReceptionCommandHandler
{
    private readonly ReceptionDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public CompleteReceptionCommandHandler(ReceptionDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result<Guid>> HandleAsync(CompleteReceptionCommand command, CancellationToken cancellationToken = default)
    {
        var record = ReceptionRecord.Create(command.RequestId);

        _dbContext.ReceptionRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new DeviceReceivedEvent(
            command.RequestId,
            record.ReceivedAt), cancellationToken);

        return Result.Success(record.Id);
    }
}
