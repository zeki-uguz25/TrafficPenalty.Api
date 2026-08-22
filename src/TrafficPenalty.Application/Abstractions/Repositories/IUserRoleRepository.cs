namespace TrafficPenalty.Application.Abstractions.Repositories;

public interface IUserRoleRepository
{
    Task<List<string>> GetPermissionCodesAsync(string userId, CancellationToken cancellationToken);
}
