using RepairShop.Request.Entities;
using RepairShop.Request.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

namespace RepairShop.Request.Commands;

public record CreateRequestCommand(
    int DeviceTypeId,
    string DeviceTypeName,
    string DeviceModel,
    string? DeviceSerialNumber,
    string ClientName,
    string ClientEmail,
    string? ClientPhone,
    string? ClientAddress,
    string? ClientCountry,
    string IssueDescription);

public class CreateRequestCommandHandler
{
    private readonly RequestDbContext _dbContext;
    private readonly IEventBus _eventBus;

    public CreateRequestCommandHandler(RequestDbContext dbContext, IEventBus eventBus)
    {
        _dbContext = dbContext;
        _eventBus = eventBus;
    }

    public async Task<Result<Guid>> HandleAsync(CreateRequestCommand command, CancellationToken cancellationToken = default)
    {
        var request = RepairRequest.Create(
            command.DeviceTypeId,
            command.DeviceTypeName,
            command.DeviceModel,
            command.DeviceSerialNumber,
            command.ClientName,
            command.ClientEmail,
            command.ClientPhone,
            command.ClientAddress,
            command.ClientCountry,
            command.IssueDescription);

        _dbContext.Requests.Add(request);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new RequestCreatedEvent(
            request.Id,
            request.ClientName,
            request.ClientEmail,
            request.DeviceTypeName,
            request.DeviceModel), cancellationToken);

        return Result.Success(request.Id);
    }
}
