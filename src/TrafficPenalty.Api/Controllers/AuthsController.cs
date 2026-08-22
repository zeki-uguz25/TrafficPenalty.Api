using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Auths.Commands;

namespace TrafficPenalty.Api.Controllers;

public class AuthsController : Controller
{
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
            return RedirectToAction("Index", "Home");

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginCommandRequest request)
    {
        try
        {
            await _sender.SendAsync<bool>(request);
            return RedirectToAction("Index", "Home");
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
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
