using Microsoft.EntityFrameworkCore;
using RepairShop.Billing.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Billing.Commands;

public record CancelBillingCommand(Guid BillingId);

public class CancelBillingCommandHandler
{
    private readonly BillingDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public CancelBillingCommandHandler(BillingDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result> HandleAsync(CancelBillingCommand command, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.BillingRecords
            .FirstOrDefaultAsync(r => r.Id == command.BillingId, cancellationToken);

        if (record == null)
        {
            return Result.Failure("Billing record not found");
        }

        record.Cancel();
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new BillingCanceledEvent(
            record.RequestId,
            record.Id,
            DateTime.UtcNow), cancellationToken);

        return Result.Success();
    }
}
