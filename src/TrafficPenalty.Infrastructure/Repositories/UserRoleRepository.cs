using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Persistence;

namespace TrafficPenalty.Infrastructure.Repositories;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly AppDbContext _dbContext;

    public UserRoleRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<string>> GetPermissionCodesAsync(string userId, CancellationToken cancellationToken)
    {
        return _dbContext.UserRoles
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role!.RolePermissions!)
            .Select(p => p.PermissionCode)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
