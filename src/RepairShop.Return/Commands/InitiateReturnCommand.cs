using Microsoft.EntityFrameworkCore;
using RepairShop.Return.Persistence;
using RepairShop.Shared.Common;

namespace RepairShop.Return.Commands;

public record InitiateReturnCommand(Guid ReturnId, string TrackingId);

public class InitiateReturnCommandHandler
{
    private readonly ReturnDbContext _dbContext;

    public InitiateReturnCommandHandler(ReturnDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result> HandleAsync(InitiateReturnCommand command, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.ReturnRecords
            .FirstOrDefaultAsync(r => r.Id == command.ReturnId, cancellationToken);

        if (record == null)
        {
            return Result.Failure("Return record not found");
        }

        record.Initiate(command.TrackingId);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
