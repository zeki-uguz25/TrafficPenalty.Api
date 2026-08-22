namespace TrafficPenalty.Application.Common;

/// <summary>
/// Koşullu exception fırlatmayı tek satıra indiren yardımcı (SalifyPMS'teki
/// OpenCrafter.Core.Exceptions.Extensions.ExceptionExtensions.IfTrueThrow ile aynı desen):
/// `(kosul).IfTrueThrow(new Exception(...));` şeklinde kullanılır.
/// </summary>
public static class ExceptionExtensions
{
    public static void IfTrueThrow(this bool value, Exception exception)
    {
        if (value)
            throw exception;
    }
}
