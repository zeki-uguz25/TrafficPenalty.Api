using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrafficPenalty.Api.Authorization;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Handlers.Vehicles.Commands;
using TrafficPenalty.Application.Handlers.Vehicles.Permissions;
using TrafficPenalty.Application.Handlers.Vehicles.Queries;

namespace TrafficPenalty.Api.Controllers;

[Authorize]
public class VehiclesController : Controller
{
    private readonly ISender _sender;

    public VehiclesController(ISender sender)
    {
        _sender = sender;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var vehicles = await _sender.SendAsync(new GetVehiclesQueryRequest(), cancellationToken);
        return View(vehicles);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var vehicle = await _sender.SendAsync(new GetVehicleDetailQueryRequest { Id = id }, cancellationToken);

        if (vehicle is null)
            return NotFound();

        return View(vehicle);
    }

    [Permission(VehiclePermissions.Create)]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [Permission(VehiclePermissions.Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateVehicleCommandRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _sender.SendAsync<int>(request, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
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

        return View(request);
    }

    [Permission(VehiclePermissions.Update)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateVehicleCommandRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _sender.SendAsync<bool>(request, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
