namespace TrafficPenalty.Application.Abstractions.Services;

/// <summary>
/// Giriş yapan kullanıcının kimliğine ve izinlerine erişim sağlar. HttpContext'e bağımlı
/// olduğu için implementasyonu Infrastructure katmanında yer alır.
/// </summary>
public interface ICurrentUserService
{
    string GetUserId();
    string GetFullName();
    bool HasPermission(string permissionCode);
}
