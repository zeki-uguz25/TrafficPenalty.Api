using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Api.Common;
using TrafficPenalty.Application.Cqrs;

namespace TrafficPenalty.Api.Controllers;

/// <summary>
/// Command gönderip ValidationException oluşursa formu (kullanıcının girdiği verilerle) hata
/// mesajıyla birlikte tekrar gösteren, KeyNotFoundException oluşursa 404 dönen ortak akışı
/// toplar. Beklenmeyen hatalar buraya değil, GlobalExceptionMiddleware'e bırakılır.
/// </summary>
public abstract class BaseController : Controller
{
    /// <summary>
    /// modal.js'in fetch/form-submit isteklerinde gönderdiği başlığa bakarak isteğin
    /// modal içinden mi (partial/JSON dönmeli) yoksa normal sayfa navigasyonundan mı
    /// (tam View/redirect dönmeli) geldiğini ayırt eder.
    /// </summary>
    protected bool IsAjaxRequest => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

    /// <summary>
    /// Başarısız olunca aynı sayfayı (View ile) formu koruyarak tekrar gösterir.
    /// </summary>
    protected async Task<IActionResult> ExecuteCommandAsync<TResponse>(
        ICommand<TResponse> command,
        ISender sender,
        Func<IActionResult> onSuccess,
        Func<IActionResult> onValidationError,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await sender.SendAsync(command, cancellationToken);
            return onSuccess();
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return onValidationError();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Async View dönüşü gerektiren senaryolar için (ör. formu tekrar doldurmadan önce
    /// ek veri sorgulanması gerektiğinde).
    /// </summary>
    protected async Task<IActionResult> ExecuteCommandAsync<TResponse>(
        ICommand<TResponse> command,
        ISender sender,
        Func<IActionResult> onSuccess,
        Func<Task<IActionResult>> onValidationError,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await sender.SendAsync(command, cancellationToken);
            return onSuccess();
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await onValidationError();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Başarısız olunca (form yerine) bir sayfaya redirect edilmesi gereken senaryolar için
    /// (ör. Details sayfasındaki gömülü onay/ret formları). Hata mesajı TempData ile taşınır.
    /// </summary>
    protected async Task<IActionResult> ExecuteCommandWithRedirectAsync<TResponse>(
        ICommand<TResponse> command,
        ISender sender,
        Func<IActionResult> onResult,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await sender.SendAsync(command, cancellationToken);
        }
        catch (ValidationException ex)
        {
            TempData[TempDataKeys.ErrorMessage] = ex.Message;
        }
        catch (KeyNotFoundException ex)
        {
            TempData[TempDataKeys.ErrorMessage] = ex.Message;
        }

        return onResult();
    }
}
