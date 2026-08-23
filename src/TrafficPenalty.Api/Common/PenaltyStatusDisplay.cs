using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Api.Common;

/// <summary>
/// PenaltyStatus enum değerlerinin ekranda gösterilen metnini belirler. Enum adı (DB/kod
/// tarafında kullanılan teknik değer) değişmeden, görünen etiket dil dosyalarından (TR/EN)
/// geliyor — bu sayede dil değiştirildiğinde durum metinleri de çeviriliyor.
/// </summary>
public static class PenaltyStatusDisplay
{
    public static string GetLabel(PenaltyStatus status) => status switch
    {
        PenaltyStatus.Yeni => ApplicationResources.PenaltyStatusNewLabel,
        PenaltyStatus.YoneticiOnayinda => ApplicationResources.PenaltyStatusManagerApprovalLabel,
        PenaltyStatus.FinansOnayinda => ApplicationResources.PenaltyStatusFinanceApprovalLabel,
        PenaltyStatus.Tamamlandi => ApplicationResources.PenaltyStatusCompletedLabel,
        PenaltyStatus.Reddedildi => ApplicationResources.PenaltyStatusRejectedLabel,
        _ => status.ToString()
    };
}
