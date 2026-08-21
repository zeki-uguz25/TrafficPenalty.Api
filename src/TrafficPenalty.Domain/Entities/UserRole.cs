namespace TrafficPenalty.Domain.Entities;

/// <summary>
/// Bir kullanıcının (Identity User, UserId string olarak tutulur) bir role atanmasını temsil eder.
/// </summary>
public class UserRole
{
    public int Id { get; private set; }
    public string UserId { get; private set; } = null!;
    public int RoleId { get; private set; }
    public Role Role { get; private set; } = null!;

    private UserRole()
    {
        // EF Core için
    }

    public UserRole(string userId, int roleId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("Kullanıcı belirtilmelidir.", nameof(userId));

        UserId = userId;
        RoleId = roleId;
    }
}
