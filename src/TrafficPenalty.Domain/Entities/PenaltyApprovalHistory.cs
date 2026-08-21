using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Domain.Entities;

public class PenaltyApprovalHistory
{
    public int Id { get; private set; }
    public int PenaltyId { get; private set; }
    public Penalty Penalty { get; private set; } = null!;

    public string ActionByUserId { get; private set; } = null!;
    public DateTime ActionDate { get; private set; }
    public ApprovalActionType ActionType { get; private set; }
    public string? Description { get; private set; }
    public PenaltyStatus PreviousStatus { get; private set; }
    public PenaltyStatus NewStatus { get; private set; }

    private PenaltyApprovalHistory()
    {
        // EF Core için
    }

    internal PenaltyApprovalHistory(
        int penaltyId,
        string actionByUserId,
        ApprovalActionType actionType,
        string? description,
        PenaltyStatus previousStatus,
        PenaltyStatus newStatus)
    {
        PenaltyId = penaltyId;
        ActionByUserId = actionByUserId;
        ActionDate = DateTime.UtcNow;
        ActionType = actionType;
        Description = description;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
    }
}
