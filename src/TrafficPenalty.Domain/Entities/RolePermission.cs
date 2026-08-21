namespace TrafficPenalty.Domain.Entities;

/// <summary>
/// Bir role tanımlı tek bir izin kodu (ör. "Penalty.Approve.Yonetici").
/// </summary>
public class RolePermission
{
    public int Id { get; private set; }
    public int RoleId { get; private set; }
    public Role Role { get; private set; } = null!;
    public string PermissionCode { get; private set; } = null!;

    private RolePermission()
    {
        // EF Core için
    }

    internal RolePermission(int roleId, string permissionCode)
    {
        RoleId = roleId;
        PermissionCode = permissionCode;
    }
}
