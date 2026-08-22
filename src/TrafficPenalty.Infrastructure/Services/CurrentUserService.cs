using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TrafficPenalty.Application.Abstractions.Services;

namespace TrafficPenalty.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private const string PermissionClaimType = "permission";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException("Giriş yapmış bir kullanıcı bulunamadı.");

        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return string.IsNullOrWhiteSpace(userId)
            ? throw new UnauthorizedAccessException("Giriş yapmış bir kullanıcı bulunamadı.")
            : userId;
    }

    public string GetFullName()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.FindFirst(ClaimTypes.Name)?.Value ?? "Bilinmeyen Kullanıcı";
    }

    public bool HasPermission(string permissionCode)
    {
        if (string.IsNullOrEmpty(permissionCode))
            return false;

        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
            return false;

        return user.Claims.Any(c => c.Type == PermissionClaimType && c.Value == permissionCode);
    }
}
