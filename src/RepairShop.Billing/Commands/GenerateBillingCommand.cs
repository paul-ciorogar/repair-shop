using RepairShop.Billing.Entities;
using RepairShop.Billing.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Billing.Commands;

public record GenerateBillingCommand(Guid RequestId, decimal TotalCost);

public class GenerateBillingCommandHandler
{
    private readonly BillingDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public GenerateBillingCommandHandler(BillingDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result<Guid>> HandleAsync(GenerateBillingCommand command, CancellationToken cancellationToken = default)
    {
        var record = BillingRecord.Create(command.RequestId, command.TotalCost);

        _dbContext.BillingRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new BillingGeneratedEvent(
            command.RequestId,
            record.Id,
            record.TotalCost,
            record.GeneratedAt), cancellationToken);

        return Result.Success(record.Id);
    }
}
