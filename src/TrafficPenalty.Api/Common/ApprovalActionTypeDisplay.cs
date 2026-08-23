using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Api.Common;

/// <summary>
/// ApprovalActionType enum değerlerinin ekranda gösterilen metnini belirler; TR/EN dil
/// dosyalarından gelir, dil değiştirildiğinde işlem tipi metinleri de çevirilir.
/// </summary>
public static class ApprovalActionTypeDisplay
{
    public static string GetLabel(ApprovalActionType actionType) => actionType switch
    {
        ApprovalActionType.Onay => ApplicationResources.ApprovalActionApproveLabel,
        ApprovalActionType.Ret => ApplicationResources.ApprovalActionRejectLabel,
        ApprovalActionType.YenidenAcma => ApplicationResources.ApprovalActionReopenLabel,
        ApprovalActionType.Duzenleme => ApplicationResources.ApprovalActionEditLabel,
        _ => actionType.ToString()
    };
}
