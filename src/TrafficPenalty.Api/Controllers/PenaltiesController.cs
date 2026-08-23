using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Api.Authorization;
using TrafficPenalty.Api.Common;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Penalties.Commands;
using TrafficPenalty.Application.Handlers.Penalties.Permissions;
using TrafficPenalty.Application.Handlers.Penalties.Queries;
using TrafficPenalty.Application.Handlers.Vehicles.Queries;
using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Api.Controllers;

[Authorize]
public class PenaltiesController : BaseController
{
    private readonly ISender _sender;

    public PenaltiesController(ISender sender)
    {
        _sender = sender;
    }

    public async Task<IActionResult> Index(PenaltyStatus? status, string? plateNumber, int pageIndex, CancellationToken cancellationToken)
    {
        var penalties = await _sender.SendAsync(
            new GetPenaltiesQueryRequest
            {
                Status = status,
                PlateNumber = plateNumber,
                PageIndex = pageIndex < 1 ? 1 : pageIndex
            },
            cancellationToken);

        return View(penalties);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var penalty = await _sender.SendAsync(new GetPenaltyDetailQueryRequest { Id = id }, cancellationToken);

        if (penalty is null)
            return NotFound();

        return View(penalty);
    }

    [Permission(PenaltyPermissions.Create)]
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var vehicles = await _sender.SendAsync(new GetVehiclesQueryRequest { PageSize = int.MaxValue }, cancellationToken);
        ViewBag.Vehicles = vehicles.Items;
        return IsAjaxRequest ? PartialView("_CreateForm", new CreatePenaltyCommandRequest()) : View();
    }

    [Permission(PenaltyPermissions.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        return await ExecuteCommandAsync<int>(
            request,
            _sender,
            onSuccess: () => IsAjaxRequest
                ? Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) })
                : RedirectToAction(nameof(Index)),
            onValidationError: async () =>
            {
                var vehicles = await _sender.SendAsync(new GetVehiclesQueryRequest { PageSize = int.MaxValue }, cancellationToken);
                ViewBag.Vehicles = vehicles.Items;
                return IsAjaxRequest ? PartialView("_CreateForm", request) : View(request);
            },
            cancellationToken);
    }

    [Permission(PenaltyPermissions.Update)]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var penalty = await _sender.SendAsync(new GetPenaltyDetailQueryRequest { Id = id }, cancellationToken);

        if (penalty is null)
            return NotFound();

        if (penalty.Status != PenaltyStatus.YoneticiOnayinda)
        {
            TempData[TempDataKeys.ErrorMessage] = string.Format(ApplicationResources.PenaltyCannotBeUpdated, penalty.Status);
            return IsAjaxRequest
                ? Json(new { success = false, redirectUrl = Url.Action(nameof(Index)) })
                : RedirectToAction(nameof(Index));
        }

        var request = new UpdatePenaltyCommandRequest
        {
            Id = penalty.Id,
            Amount = penalty.Amount,
            PenaltyDate = penalty.PenaltyDate,
            Description = penalty.Description,
            Location = penalty.Location
        };

        return IsAjaxRequest ? PartialView("_EditForm", request) : View(request);
    }

    [Permission(PenaltyPermissions.Update)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(UpdatePenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandAsync<bool>(
            request,
            _sender,
            onSuccess: () => IsAjaxRequest
                ? Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) })
                : RedirectToAction(nameof(Index)),
            onValidationError: () => IsAjaxRequest ? PartialView("_EditForm", request) : View(request),
            cancellationToken);
    }

    [Permission(PenaltyPermissions.ApproveYonetici, PenaltyPermissions.ApproveFinans)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Approve(ApprovePenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandWithRedirectAsync<bool>(
            request,
            _sender,
            onResult: () => RedirectToAction(nameof(Details), new { id = request.PenaltyId }),
            cancellationToken);
    }

    [Permission(PenaltyPermissions.RejectYonetici, PenaltyPermissions.RejectFinans)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reject(RejectPenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandWithRedirectAsync<bool>(
            request,
            _sender,
            onResult: () => RedirectToAction(nameof(Details), new { id = request.PenaltyId }),
            cancellationToken);
    }

    [Permission(PenaltyPermissions.Reopen)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reopen(ReopenPenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandWithRedirectAsync<bool>(
            request,
            _sender,
            onResult: () => RedirectToAction(nameof(Details), new { id = request.PenaltyId }),
            cancellationToken);
    }

    [Permission(PenaltyPermissions.Delete)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return ExecuteCommandWithRedirectAsync<bool>(
            new DeletePenaltyCommandRequest { Id = id },
            _sender,
            onResult: () => RedirectToAction(nameof(Index)),
            cancellationToken);
    }
}
