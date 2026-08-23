using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Api.Common;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Profile.Commands;
using TrafficPenalty.Application.Handlers.Profile.Queries;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Api.Controllers;

[Authorize]
public class ProfileController : BaseController
{
    private readonly ISender _sender;

    public ProfileController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var profile = await _sender.SendAsync(new GetProfileQueryRequest(), cancellationToken);

        return View(new ProfilePageViewModel
        {
            Profile = profile,
            UpdateForm = new UpdateProfileCommandRequest { UserName = profile.UserName, Email = profile.Email }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Index(UpdateProfileCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandAsync<bool>(
            request,
            _sender,
            onSuccess: () =>
            {
                TempData[TempDataKeys.SuccessMessage] = ApplicationResources.ProfileUpdatedMessage;
                return RedirectToAction(nameof(Index));
            },
            onValidationError: async () =>
            {
                var profile = await _sender.SendAsync(new GetProfileQueryRequest(), cancellationToken);
                return View(new ProfilePageViewModel { Profile = profile, UpdateForm = request });
            },
            cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> ChangePassword(ChangePasswordCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandAsync<bool>(
            request,
            _sender,
            onSuccess: () =>
            {
                TempData[TempDataKeys.SuccessMessage] = ApplicationResources.PasswordChangedMessage;
                return RedirectToAction(nameof(Index));
            },
            onValidationError: async () =>
            {
                var profile = await _sender.SendAsync(new GetProfileQueryRequest(), cancellationToken);
                return View(nameof(Index), new ProfilePageViewModel
                {
                    Profile = profile,
                    UpdateForm = new UpdateProfileCommandRequest { UserName = profile.UserName, Email = profile.Email },
                    PasswordForm = request
                });
            },
            cancellationToken);
    }

    [HttpGet]
    public IActionResult Settings()
    {
        return View();
    }
}
