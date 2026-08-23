namespace TrafficPenalty.Api.Common;

/// <summary>
/// TempData sözlüğünde kullanılan anahtarları tek bir yerde toplar; hem controller hem
/// view tarafında aynı string'in tekrarlanmasını önler.
/// </summary>
public static class TempDataKeys
{
    public const string ErrorMessage = "ErrorMessage";
    public const string SuccessMessage = "SuccessMessage";
}
