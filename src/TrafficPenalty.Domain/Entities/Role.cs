namespace TrafficPenalty.Domain.Entities;

public class Role
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;

    public ICollection<RolePermission>? RolePermissions { get; set; }
}
