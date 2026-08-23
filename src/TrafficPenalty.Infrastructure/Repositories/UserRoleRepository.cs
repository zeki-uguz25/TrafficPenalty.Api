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

    public async Task<Dictionary<string, string>> GetUserNamesAsync(IEnumerable<string> userIds, CancellationToken cancellationToken)
    {
        var ids = userIds.Distinct().ToList();

        return await _dbContext.Users
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.UserName ?? u.Email ?? u.Id, cancellationToken);
    }

    public async Task<List<(string Code, string Name)>> GetAllRolesAsync(CancellationToken cancellationToken)
    {
        var roles = await _dbContext.Roles
            .OrderBy(r => r.Name)
            .Select(r => new { r.Code, r.Name })
            .ToListAsync(cancellationToken);

        return roles.Select(r => (r.Code, r.Name)).ToList();
    }

    public Task<int?> GetRoleIdByCodeAsync(string roleCode, CancellationToken cancellationToken)
    {
        return _dbContext.Roles
            .Where(r => r.Code == roleCode)
            .Select(r => (int?)r.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Dictionary<string, string>> GetRoleNamesByUserIdsAsync(IEnumerable<string> userIds, CancellationToken cancellationToken)
    {
        var ids = userIds.Distinct().ToList();

        var rows = await _dbContext.UserRoles
            .Where(ur => ids.Contains(ur.UserId))
            .Select(ur => new { ur.UserId, RoleName = ur.Role!.Name })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(r => r.UserId)
            .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(r => r.RoleName)));
    }
}
