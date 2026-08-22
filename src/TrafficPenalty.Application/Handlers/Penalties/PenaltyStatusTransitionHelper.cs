using FluentValidation;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Penalties;

/// <summary>
/// Onay sürecinin durum geçiş kurallarını tek bir yerde toplar; Approve/Reject/Reopen
/// handler'ları bu kuralları burada uygular ve ilgili PenaltyApprovalHistory kaydını üretir.
/// </summary>
public static class PenaltyStatusTransitionHelper
{
    public static PenaltyApprovalHistory Approve(Penalty penalty, string userId, string? description)
    {
        var previousStatus = penalty.Status;

        var nextStatus = previousStatus switch
        {
            PenaltyStatus.YoneticiOnayinda => PenaltyStatus.FinansOnayinda,
            PenaltyStatus.FinansOnayinda => PenaltyStatus.Tamamlandi,
            _ => throw new ValidationException($"'{previousStatus}' durumundaki bir ceza onaylanamaz.")
        };

        penalty.Status = nextStatus;
        penalty.UpdatedAt = DateTime.UtcNow;

        return BuildHistory(penalty.Id, userId, ApprovalActionType.Onay, description, previousStatus, nextStatus);
    }

    public static PenaltyApprovalHistory Reject(Penalty penalty, string userId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ValidationException("Ret nedeni belirtilmelidir.");

        var previousStatus = penalty.Status;

        if (previousStatus is not (PenaltyStatus.YoneticiOnayinda or PenaltyStatus.FinansOnayinda))
            throw new ValidationException($"'{previousStatus}' durumundaki bir ceza reddedilemez.");

        penalty.Status = PenaltyStatus.Reddedildi;
        penalty.UpdatedAt = DateTime.UtcNow;

        return BuildHistory(penalty.Id, userId, ApprovalActionType.Ret, reason.Trim(), previousStatus, penalty.Status);
    }

    public static PenaltyApprovalHistory Reopen(Penalty penalty, string adminUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ValidationException("Yeniden açma nedeni belirtilmelidir.");

        var previousStatus = penalty.Status;

        if (previousStatus is not (PenaltyStatus.Reddedildi or PenaltyStatus.Tamamlandi))
            throw new ValidationException($"'{previousStatus}' durumundaki bir ceza yeniden açılamaz.");

        // Yeniden açılan kayıt, ilk oluşturulduğundaki gibi tekrar Yönetici Onayı aşamasına düşer.
        penalty.Status = PenaltyStatus.YoneticiOnayinda;
        penalty.UpdatedAt = DateTime.UtcNow;

        return BuildHistory(penalty.Id, adminUserId, ApprovalActionType.YenidenAcma, reason.Trim(), previousStatus, penalty.Status);
    }

    private static PenaltyApprovalHistory BuildHistory(
        int penaltyId,
        string userId,
        ApprovalActionType actionType,
        string? description,
        PenaltyStatus previousStatus,
        PenaltyStatus newStatus)
    {
        return new PenaltyApprovalHistory
        {
            PenaltyId = penaltyId,
            ActionByUserId = userId,
            ActionDate = DateTime.UtcNow,
            ActionType = actionType,
            Description = description,
            PreviousStatus = previousStatus,
            NewStatus = newStatus
        };
    }
}
