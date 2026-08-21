namespace TrafficPenalty.Domain.Entities;

/// <summary>
/// Sistemdeki bir rolü temsil eder (Admin, Yonetici, Finans). ASP.NET Identity'nin
/// hazır IdentityRole yapısı yerine, hangi rolün hangi izinlere sahip olduğunu
/// esnek biçimde yönetebilmek için kendi Role/RolePermission yapımızı kullanıyoruz.
/// </summary>
public class Role
{
    public int Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;

    private readonly List<RolePermission> _rolePermissions = new();
    public IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions.AsReadOnly();

    private Role()
    {
        // EF Core için
    }

    public Role(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Rol kodu boş olamaz.", nameof(code));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Rol adı boş olamaz.", nameof(name));

        Code = code.Trim();
        Name = name.Trim();
    }

    public void AddPermission(string permissionCode)
    {
        if (string.IsNullOrWhiteSpace(permissionCode))
            throw new ArgumentException("İzin kodu boş olamaz.", nameof(permissionCode));

        if (_rolePermissions.Any(p => p.PermissionCode == permissionCode))
            return;

        _rolePermissions.Add(new RolePermission(Id, permissionCode));
    }
}
