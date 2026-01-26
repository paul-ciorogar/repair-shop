using RepairShop.Investigation.Entities;
using RepairShop.Investigation.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Investigation.Commands;

public record CompleteInvestigationCommand(Guid RequestId, string DiagnosticResults);

public class CompleteInvestigationCommandHandler
{
    private readonly InvestigationDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public CompleteInvestigationCommandHandler(InvestigationDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result<Guid>> HandleAsync(CompleteInvestigationCommand command, CancellationToken cancellationToken = default)
    {
        var report = InvestigationReport.Create(command.RequestId, command.DiagnosticResults);

        _dbContext.InvestigationReports.Add(report);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new InvestigationCompletedEvent(
            command.RequestId,
            report.DiagnosticResults,
            report.InvestigatedAt), cancellationToken);

        return Result.Success(report.Id);
    }
}
