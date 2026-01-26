using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Entities;
using RepairShop.Request.Persistence;

namespace RepairShop.Request.Queries;

public record GetAllRequestsQuery;

public class GetAllRequestsQueryHandler
{
    private readonly RequestDbContext _dbContext;

    public GetAllRequestsQueryHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<RepairRequest>> HandleAsync(GetAllRequestsQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Requests
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
