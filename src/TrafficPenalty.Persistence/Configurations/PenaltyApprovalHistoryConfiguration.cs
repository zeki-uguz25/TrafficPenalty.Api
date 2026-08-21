using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrafficPenalty.Domain.Entities;

namespace TrafficPenalty.Persistence.Configurations;

public class PenaltyApprovalHistoryConfiguration : IEntityTypeConfiguration<PenaltyApprovalHistory>
{
    public void Configure(EntityTypeBuilder<PenaltyApprovalHistory> builder)
    {
        builder.ToTable("PenaltyApprovalHistories");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.ActionByUserId)
            .IsRequired();

        builder.Property(h => h.ActionDate)
            .IsRequired();

        builder.Property(h => h.ActionType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(h => h.Description)
            .HasMaxLength(1000);

        builder.Property(h => h.PreviousStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(h => h.NewStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);
    }
}
