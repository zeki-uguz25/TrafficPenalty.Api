using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Persistence.Identity;

namespace TrafficPenalty.Persistence.Seeder;

/// <summary>
/// TrafficPenalty.Deploy.Datas paylaşılan projesindeki roles.json ve users.json dosyalarından
/// rol/izin/kullanıcı verisini okuyup veritabanıyla senkronize eder (SalifyPMS'teki ClaimSeeder
/// ile aynı sorumluluk ve isim: roller+izinler ve başlangıç kullanıcıları tek bir seeder'da
/// birleşik). İş verisi (Araç/Ceza) burada seed edilmez; bunlar gerçek kullanım sırasında Admin
/// tarafından oluşturulur.
/// </summary>
public class ClaimSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly UserManager<User> _userManager;

    public ClaimSeeder(AppDbContext dbContext, UserManager<User> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedUsersAsync();
    }

    private async Task SeedRolesAsync()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "roles.json");
        if (!File.Exists(path))
            return;

        var json = await File.ReadAllTextAsync(path);
        var rolesFromJson = JsonSerializer.Deserialize<List<SeedRoleModel>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (rolesFromJson is null || rolesFromJson.Count == 0)
            return;

        foreach (var item in rolesFromJson)
        {
            var role = await _dbContext.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Code == item.Code);

            if (role is null)
            {
                role = new Role { Code = item.Code, Name = item.Name };
                _dbContext.Roles.Add(role);
                await _dbContext.SaveChangesAsync();
            }
            else
            {
                role.Name = item.Name;
            }

            role.RolePermissions ??= new List<RolePermission>();

            foreach (var permissionCode in item.Permissions)
            {
                if (!role.RolePermissions.Any(p => p.PermissionCode == permissionCode))
                {
                    role.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionCode = permissionCode });
                }
            }

            var permissionsToRemove = role.RolePermissions
                .Where(p => !item.Permissions.Contains(p.PermissionCode))
                .ToList();

            foreach (var permission in permissionsToRemove)
            {
                role.RolePermissions.Remove(permission);
            }
        }

        await _dbContext.SaveChangesAsync();
    }

    private async Task SeedUsersAsync()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "users.json");
        if (!File.Exists(path))
            return;

        var json = await File.ReadAllTextAsync(path);
        var usersFromJson = JsonSerializer.Deserialize<List<SeedUserModel>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (usersFromJson is null || usersFromJson.Count == 0)
            return;

        foreach (var item in usersFromJson)
        {
            var user = await _userManager.FindByEmailAsync(item.Email);

            if (user is null)
            {
                user = new User
                {
                    UserName = item.UserName,
                    Email = item.Email,
                    EmailConfirmed = true,
                    FirstName = item.FirstName,
                    LastName = item.LastName
                };

                var result = await _userManager.CreateAsync(user, item.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException(string.Format(ApplicationResources.UserCreationFailed, item.Email, errors));
                }
            }
            else if (user.UserName != item.UserName)
            {
                await _userManager.SetUserNameAsync(user, item.UserName);
            }

            var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Code == item.RoleCode);
            if (role is null)
                continue;

            var hasRole = await _dbContext.UserRoles
                .AnyAsync(ur => ur.UserId == user.Id && ur.RoleId == role.Id);

            if (!hasRole)
            {
                _dbContext.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
            }
        }

        await _dbContext.SaveChangesAsync();
    }
}

public class SeedRoleModel
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public List<string> Permissions { get; set; } = [];
}

public class SeedUserModel
{
    public string Email { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string RoleCode { get; set; } = null!;
}
