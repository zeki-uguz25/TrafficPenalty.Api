using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;

        (user?.Identity?.IsAuthenticated != true)
            .IfTrueThrow(new UnauthorizedAccessException(ApplicationResources.UserNotAuthenticated));

        var userId = user!.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        string.IsNullOrWhiteSpace(userId)
            .IfTrueThrow(new UnauthorizedAccessException(ApplicationResources.UserNotAuthenticated));

        return userId!;
    }

    public string GetFullName()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.FindFirst(ClaimTypes.Name)?.Value ?? ApplicationResources.UnknownUser;
    }

    public bool HasPermission(string permissionCode)
    {
        if (string.IsNullOrEmpty(permissionCode))
            return false;

        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
            return false;

        return user.Claims.Any(c => c.Type == PermissionClaimTypes.Permission && c.Value == permissionCode);
    }
}
