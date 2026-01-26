using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Entities;
using RepairShop.Request.Persistence;
using RepairShop.Shared.Common;

namespace RepairShop.Request.Queries;

public record GetRequestsByStatusQuery(RequestStatus Status);

public class GetRequestsByStatusQueryHandler
{
    private readonly RequestDbContext _dbContext;

    public GetRequestsByStatusQueryHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<RepairRequest>> HandleAsync(GetRequestsByStatusQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Requests
            .AsNoTracking()
            .Where(r => r.Status == query.Status)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
