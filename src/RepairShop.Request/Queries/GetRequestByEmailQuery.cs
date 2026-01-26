using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Entities;
using RepairShop.Request.Persistence;

namespace RepairShop.Request.Queries;

public record GetRequestByEmailQuery(string Email);

public class GetRequestByEmailQueryHandler
{
    private readonly RequestDbContext _dbContext;

    public GetRequestByEmailQueryHandler(RequestDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<RepairRequest>> HandleAsync(GetRequestByEmailQuery query, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Requests
            .AsNoTracking()
            .Where(r => r.ClientEmail == query.Email)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
