using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Api.Authorization;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Vehicles.Commands;
using TrafficPenalty.Application.Handlers.Vehicles.Permissions;
using TrafficPenalty.Application.Handlers.Vehicles.Queries;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Api.Controllers;

[Authorize]
public class VehiclesController : BaseController
{
    private readonly ISender _sender;

    public VehiclesController(ISender sender)
    {
        _sender = sender;
    }

    public async Task<IActionResult> Index(string? plateNumber, VehicleType? vehicleType, int pageIndex, CancellationToken cancellationToken)
    {
        var vehicles = await _sender.SendAsync(
            new GetVehiclesQueryRequest
            {
                PlateNumber = plateNumber,
                VehicleType = vehicleType,
                PageIndex = pageIndex < 1 ? 1 : pageIndex
            },
            cancellationToken);

        return View(vehicles);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var vehicle = await _sender.SendAsync(new GetVehicleDetailQueryRequest { Id = id }, cancellationToken);

        if (vehicle is null)
            return NotFound();

        return IsAjaxRequest ? PartialView("_DetailsView", vehicle) : View(vehicle);
    }

    [Permission(VehiclePermissions.Create)]
    [HttpGet]
    public IActionResult Create()
    {
        return IsAjaxRequest ? PartialView("_CreateForm", new CreateVehicleCommandRequest()) : View();
    }

    [Permission(VehiclePermissions.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(CreateVehicleCommandRequest request, CancellationToken cancellationToken)
    {
        return ExecuteCommandAsync<int>(
            request,
            _sender,
            onSuccess: () => IsAjaxRequest
                ? Json(new { success = true, redirectUrl = Url.Action(nameof(Index)) })
                : RedirectToAction(nameof(Index)),
            onValidationError: () => IsAjaxRequest ? PartialView("_CreateForm", request) : View(request),
            cancellationToken);
    }

    [Permission(VehiclePermissions.Update)]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var vehicle = await _sender.SendAsync(new GetVehicleDetailQueryRequest { Id = id }, cancellationToken);

        if (vehicle is null)
            return NotFound();

        var request = new UpdateVehicleCommandRequest
        {
            Id = vehicle.Id,
            PlateNumber = vehicle.PlateNumber,
            VehicleType = vehicle.VehicleType,
            Brand = vehicle.Brand,
            Model = vehicle.Model
        };

        return IsAjaxRequest ? PartialView("_EditForm", request) : View(request);
    }

    [Permission(VehiclePermissions.Update)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Edit(UpdateVehicleCommandRequest request, CancellationToken cancellationToken)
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

    [Permission(VehiclePermissions.Delete)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return ExecuteCommandWithRedirectAsync<bool>(
            new DeleteVehicleCommandRequest { Id = id },
            _sender,
            onResult: () => RedirectToAction(nameof(Index)),
            cancellationToken);
    }
}
