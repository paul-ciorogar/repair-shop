using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Entities;
using RepairShop.Request.Persistence;

namespace RepairShop.Request.Queries;

public record GetRequestQuery(Guid RequestId);

public class GetRequestQueryHandler
{
    private readonly RequestDbContext _dbContext;

    public GetRequestQueryHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RepairRequest?> HandleAsync(GetRequestQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Requests
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == query.RequestId, cancellationToken);
    }
}
