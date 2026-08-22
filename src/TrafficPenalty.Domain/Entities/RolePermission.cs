namespace TrafficPenalty.Domain.Entities;

public class RolePermission
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string PermissionCode { get; set; } = null!;

    public Role? Role { get; set; }
}
