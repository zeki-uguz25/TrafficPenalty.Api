using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Auths.Commands;

namespace TrafficPenalty.Api.Controllers;

public class AuthsController : BaseController
{
    private const string HomeControllerName = "Home";

    private readonly ISender _sender;

    public AuthsController(ISender sender)
    {
        _sender = sender;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction(nameof(HomeController.Index), HomeControllerName);

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Login(LoginCommandRequest request)
    {
        return ExecuteCommandAsync<bool>(
            request,
            _sender,
            onSuccess: () => RedirectToAction(nameof(HomeController.Index), HomeControllerName),
            onValidationError: () => View(request));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _sender.SendAsync<bool>(new LogoutCommandRequest());
        return RedirectToAction(nameof(Login));
    }
}
