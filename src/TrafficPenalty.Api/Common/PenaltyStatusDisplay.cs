using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Api.Common;

/// <summary>
/// PenaltyStatus enum değerlerinin ekranda gösterilen metnini belirler. Enum adı (DB/kod
/// tarafında kullanılan teknik değer) değişmeden, sadece görünen etiket özelleştirilebilsin
/// diye eklendi (ör. Tamamlandi -> "Onaylandı").
/// </summary>
public static class PenaltyStatusDisplay
{
    public static string GetLabel(PenaltyStatus status) => status switch
    {
        PenaltyStatus.Tamamlandi => ApplicationResources.PenaltyStatusCompletedLabel,
        _ => status.ToString()
    };
}
