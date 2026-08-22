namespace TrafficPenalty.Api.Middleware;

/// <summary>
/// Controller'larda yakalanmayan tüm beklenmeyen hataları (DB bağlantı hatası, null reference vb.)
/// tek bir yerden loglar ve kullanıcıyı genel bir hata sayfasına yönlendirir. Beklenen iş kuralı
/// ihlalleri (ör. ValidationException) form geri bildirimi gerektirdiği için burada değil,
/// ilgili controller action'ında ele alınır.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Beklenmeyen bir hata oluştu. TraceId: {TraceId}", context.TraceIdentifier);

            if (context.Response.HasStarted)
                throw;

            context.Response.Redirect("/Home/Error");
        }
    }
}
