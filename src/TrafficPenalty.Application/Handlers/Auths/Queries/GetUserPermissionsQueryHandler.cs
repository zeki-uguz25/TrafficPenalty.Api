using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Cqrs;

namespace TrafficPenalty.Application.Handlers.Auths.Queries;

public class GetUserPermissionsQueryRequest : IQuery<List<string>>
{
    public string UserId { get; set; } = null!;
}

/// <summary>
/// Kullanıcının bağlı olduğu rollerin (UserRole → Role → RolePermission) tüm izin kodlarını toplar.
/// Login sırasında bu kodlar "permission" claim'i olarak cookie'ye eklenir.
/// </summary>
public class GetUserPermissionsQueryHandler : IQueryHandler<GetUserPermissionsQueryRequest, List<string>>
{
    private readonly IUserRoleRepository _userRoleRepository;

    public GetUserPermissionsQueryHandler(IUserRoleRepository userRoleRepository)
    {
        _userRoleRepository = userRoleRepository;
    }

    public Task<List<string>> HandleAsync(GetUserPermissionsQueryRequest request, CancellationToken cancellationToken)
    {
        return _userRoleRepository.GetPermissionCodesAsync(request.UserId, cancellationToken);
    }
}
