using FluentValidation;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Resources;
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
            _ => throw new ValidationException(string.Format(ApplicationResources.PenaltyCannotBeApproved, previousStatus))
        };

        penalty.Status = nextStatus;
        penalty.UpdatedAt = DateTime.UtcNow;

        return BuildHistory(penalty.Id, userId, ApprovalActionType.Onay, description, previousStatus, nextStatus);
    }

    public static PenaltyApprovalHistory Reject(Penalty penalty, string userId, string reason)
    {
        string.IsNullOrWhiteSpace(reason)
            .IfTrueThrow(new ValidationException(ApplicationResources.RejectReasonRequired));

        var previousStatus = penalty.Status;

        (previousStatus is not (PenaltyStatus.YoneticiOnayinda or PenaltyStatus.FinansOnayinda))
            .IfTrueThrow(new ValidationException(string.Format(ApplicationResources.PenaltyCannotBeRejected, previousStatus)));

        penalty.Status = PenaltyStatus.Reddedildi;
        penalty.UpdatedAt = DateTime.UtcNow;

        return BuildHistory(penalty.Id, userId, ApprovalActionType.Ret, reason.Trim(), previousStatus, penalty.Status);
    }

    /// <summary>
    /// Cezanın tutar/tarih/konum/açıklama gibi alanlarında yapılan düzenlemeyi (durum değişikliği
    /// olmadan) onay geçmişine "Düzenleme" kaydı olarak işler. Hangi alanların değiştiği,
    /// history kaydının Description'ında eski/yeni değer özeti olarak tutulur. Sadece henüz hiç
    /// onay/red işlemi görmemiş (YoneticiOnayinda) cezalar düzenlenebilir; süreç ilerlemiş bir
    /// kayıt önce Reopen ile bu duruma geri döndürülmeden düzenlenemez.
    /// </summary>
    public static PenaltyApprovalHistory Update(Penalty penalty, string userId, string changeSummary)
    {
        (penalty.Status is not PenaltyStatus.YoneticiOnayinda)
            .IfTrueThrow(new ValidationException(string.Format(ApplicationResources.PenaltyCannotBeUpdated, penalty.Status)));

        return BuildHistory(penalty.Id, userId, ApprovalActionType.Duzenleme, changeSummary, penalty.Status, penalty.Status);
    }

    public static PenaltyApprovalHistory Reopen(Penalty penalty, string adminUserId, string reason)
    {
        string.IsNullOrWhiteSpace(reason)
            .IfTrueThrow(new ValidationException(ApplicationResources.ReopenReasonRequired));

        var previousStatus = penalty.Status;

        (previousStatus is not (PenaltyStatus.Reddedildi or PenaltyStatus.Tamamlandi))
            .IfTrueThrow(new ValidationException(string.Format(ApplicationResources.PenaltyCannotBeReopened, previousStatus)));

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
