using Microsoft.EntityFrameworkCore;
using RepairShop.Billing.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Billing.Commands;

public record AcceptBillingCommand(Guid BillingId);

public class AcceptBillingCommandHandler
{
    private readonly BillingDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public AcceptBillingCommandHandler(BillingDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result> HandleAsync(AcceptBillingCommand command, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.BillingRecords
            .FirstOrDefaultAsync(r => r.Id == command.BillingId, cancellationToken);

        if (record == null)
        {
            return Result.Failure("Billing record not found");
        }

        record.Accept();
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new BillingAcceptedEvent(
            record.RequestId,
            record.Id,
            DateTime.UtcNow), cancellationToken);

        return Result.Success();
    }
}
