using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Api.Common;

/// <summary>
/// VehicleType enum değerlerinin ekranda gösterilen metnini belirler; TR/EN dil dosyalarından
/// gelir, dil değiştirildiğinde araç tipi metinleri de çevirilir.
/// </summary>
public static class VehicleTypeDisplay
{
    public static string GetLabel(VehicleType vehicleType) => vehicleType switch
    {
        VehicleType.Binek => ApplicationResources.VehicleTypeBinekLabel,
        VehicleType.Cekici => ApplicationResources.VehicleTypeCekiciLabel,
        VehicleType.Dorse => ApplicationResources.VehicleTypeDorseLabel,
        VehicleType.KiralikArac => ApplicationResources.VehicleTypeKiralikAracLabel,
        _ => vehicleType.ToString()
    };
}
