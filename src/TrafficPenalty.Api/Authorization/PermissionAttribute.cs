using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using TrafficPenalty.Application.Abstractions.Services;

namespace TrafficPenalty.Api.Authorization;

/// <summary>
/// Kullanıcının cookie'sindeki "permission" claim'leri arasında belirtilen izin kodlarından
/// en az birinin bulunup bulunmadığını kontrol eder. SalifyPMS'teki PermissionAttribute ile
/// aynı mantık: [Permission(VehiclePermissions.Create)] şeklinde kullanılır.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class PermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _permissions;

    public PermissionAttribute(params string[] permissions)
    {
        _permissions = permissions;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new Microsoft.AspNetCore.Mvc.ChallengeResult();
            return;
        }

        var currentUserService = context.HttpContext.RequestServices.GetRequiredService<ICurrentUserService>();
        var hasPermission = _permissions.Any(currentUserService.HasPermission);

        if (!hasPermission)
        {
            context.Result = new Microsoft.AspNetCore.Mvc.ForbidResult();
        }
    }
}
