using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Profile.Queries;

public class GetProfileQueryRequest : IQuery<UserProfileDto>
{
}

public class GetProfileQueryHandler : IQueryHandler<GetProfileQueryRequest, UserProfileDto>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserManagementService _userManagementService;

    public GetProfileQueryHandler(ICurrentUserService currentUserService, IUserManagementService userManagementService)
    {
        _currentUserService = currentUserService;
        _userManagementService = userManagementService;
    }

    public async Task<UserProfileDto> HandleAsync(GetProfileQueryRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        return await _userManagementService.GetProfileAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.UserNotFound);
    }
}
