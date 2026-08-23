using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrafficPenalty.Api.Authorization;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Users.Commands;
using TrafficPenalty.Application.Handlers.Users.Permissions;
using TrafficPenalty.Application.Handlers.Users.Queries;

namespace TrafficPenalty.Api.Controllers;

[Authorize]
public class UsersController : BaseController
{
    private readonly ISender _sender;
    private readonly IUserRoleRepository _userRoleRepository;

    public UsersController(ISender sender, IUserRoleRepository userRoleRepository)
    {
        _sender = sender;
        _userRoleRepository = userRoleRepository;
    }

    [Permission(UserPermissions.GetList)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var users = await _sender.SendAsync(new GetUsersQueryRequest(), cancellationToken);
        return View(users);
    }

    [Permission(UserPermissions.Create)]
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewBag.Roles = await GetRoleSelectListAsync(cancellationToken);
        return IsAjaxRequest ? PartialView("_CreateForm", new CreateUserCommandRequest()) : View();
    }

    [Permission(UserPermissions.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(CreateUserCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandAsync<string>(
            request,
            _sender,
            onSuccess: () => IsAjaxRequest
                ? Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) })
                : RedirectToAction(nameof(Index)),
            onValidationError: async () =>
            {
                ViewBag.Roles = await GetRoleSelectListAsync(cancellationToken);
                return IsAjaxRequest ? PartialView("_CreateForm", request) : View(request);
            },
            cancellationToken);
    }

    private async Task<List<SelectListItem>> GetRoleSelectListAsync(CancellationToken cancellationToken)
    {
        var roles = await _userRoleRepository.GetAllRolesAsync(cancellationToken);
        return roles.Select(r => new SelectListItem(r.Name, r.Code)).ToList();
    }
}
