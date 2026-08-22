namespace TrafficPenalty.Domain.Entities;

public class UserRole
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public int RoleId { get; set; }

    public Role? Role { get; set; }
}
