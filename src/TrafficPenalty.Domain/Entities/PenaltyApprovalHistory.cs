using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Domain.Entities;

public class PenaltyApprovalHistory
{
    public int Id { get; set; }
    public int PenaltyId { get; set; }
    public Penalty? Penalty { get; set; }

    public string ActionByUserId { get; set; } = null!;
    public DateTime ActionDate { get; set; }
    public ApprovalActionType ActionType { get; set; }
    public string? Description { get; set; }
    public PenaltyStatus PreviousStatus { get; set; }
    public PenaltyStatus NewStatus { get; set; }
}
