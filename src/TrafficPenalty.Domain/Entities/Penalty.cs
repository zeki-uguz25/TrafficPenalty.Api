using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Domain.Entities;

public class Penalty
{
    public int Id { get; set; }

    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    public decimal Amount { get; set; }
    public DateTime PenaltyDate { get; set; }
    public string Description { get; set; } = null!;
    public string? Location { get; set; }

    public PenaltyStatus Status { get; set; }

    public string CreatedByUserId { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<PenaltyApprovalHistory>? ApprovalHistories { get; set; }
}
