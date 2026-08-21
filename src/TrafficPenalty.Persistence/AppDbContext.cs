using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Persistence.Identity;

namespace TrafficPenalty.Persistence;

/// <summary>
/// Identity'nin hazır rol yapısı (IdentityRole) yerine sadece kullanıcı/login altyapısı
/// (IdentityUserContext) kullanılır; rol ve izin yönetimi kendi Role/RolePermission/UserRole
/// entity'lerimiz üzerinden yapılır.
/// </summary>
public class AppDbContext : IdentityUserContext<User, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Penalty> Penalties => Set<Penalty>();
    public DbSet<PenaltyApprovalHistory> PenaltyApprovalHistories => Set<PenaltyApprovalHistory>();

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
