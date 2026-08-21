namespace TrafficPenalty.Application.Common;

/// <summary>
/// Sistemdeki izin (permission) kodları. Roller bu kodlardan bir veya birden fazlasına sahip olur;
/// yetkilendirme kontrolleri rol adı yerine bu kodlar üzerinden yapılır.
/// </summary>
public static class Permissions
{
    public const string VehicleView = "Vehicle.View";
    public const string VehicleCreate = "Vehicle.Create";
    public const string VehicleEdit = "Vehicle.Edit";

    public const string PenaltyView = "Penalty.View";
    public const string PenaltyCreate = "Penalty.Create";

    public const string PenaltyApproveYonetici = "Penalty.Approve.Yonetici";
    public const string PenaltyRejectYonetici = "Penalty.Reject.Yonetici";

    public const string PenaltyApproveFinans = "Penalty.Approve.Finans";
    public const string PenaltyRejectFinans = "Penalty.Reject.Finans";

    public const string PenaltyReopen = "Penalty.Reopen";
}
