namespace TrafficPenalty.Application.Common;

/// <summary>
/// Sistemdeki sabit rol kodları. Onay sürecindeki her aşama bir role karşılık gelir.
/// Seed data'da bu kodlarla Role kaydı oluşturulur.
/// </summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Yonetici = "Yonetici";
    public const string Finans = "Finans";
    public const string Gorevli = "Gorevli";
}
