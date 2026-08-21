using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrafficPenalty.Domain.Entities;

namespace TrafficPenalty.Persistence.Configurations;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("RolePermissions");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PermissionCode)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(p => new { p.RoleId, p.PermissionCode })
            .IsUnique();
    }
}
