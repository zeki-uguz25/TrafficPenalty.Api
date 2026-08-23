using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;

namespace TrafficPenalty.Application.Handlers.Users.Queries;

public class GetUsersQueryRequest : IQuery<List<GetUsersQueryResponse>>
{
}

public class GetUsersQueryResponse
{
    public string Id { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string RoleName { get; set; } = null!;
}

public class GetUsersQueryHandler : IQueryHandler<GetUsersQueryRequest, List<GetUsersQueryResponse>>
{
    private readonly IUserManagementService _userManagementService;
    private readonly IUserRoleRepository _userRoleRepository;

    public GetUsersQueryHandler(IUserManagementService userManagementService, IUserRoleRepository userRoleRepository)
    {
        _userManagementService = userManagementService;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<List<GetUsersQueryResponse>> HandleAsync(GetUsersQueryRequest request, CancellationToken cancellationToken)
    {
        var users = await _userManagementService.GetUsersAsync(cancellationToken);
        var roleNames = await _userRoleRepository.GetRoleNamesByUserIdsAsync(users.Select(u => u.Id), cancellationToken);

        return users
            .Select(u => new GetUsersQueryResponse
            {
                Id = u.Id,
                Email = u.Email,
                UserName = u.UserName,
                FirstName = u.FirstName,
                LastName = u.LastName,
                RoleName = roleNames.GetValueOrDefault(u.Id, string.Empty)
            })
            .ToList();
    }
}
