using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Application.Cqrs;

namespace TrafficPenalty.Api.Controllers;

/// <summary>
/// Command gönderip ValidationException oluşursa formu (kullanıcının girdiği verilerle) hata
/// mesajıyla birlikte tekrar gösteren ortak akışı toplar. Beklenmeyen hatalar buraya değil,
/// GlobalExceptionMiddleware'e bırakılır.
/// </summary>
public abstract class BaseController : Controller
{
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
    }
}
