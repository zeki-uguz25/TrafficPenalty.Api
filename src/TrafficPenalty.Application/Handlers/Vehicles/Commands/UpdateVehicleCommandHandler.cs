using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Vehicles.Commands;

public class UpdateVehicleCommandRequestValidator : AbstractValidator<UpdateVehicleCommandRequest>
{
    public UpdateVehicleCommandRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.VehicleType).IsInEnum();
    }
}

public class UpdateVehicleCommandRequest : ICommand<bool>
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = null!;
    public VehicleType VehicleType { get; set; }
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
}

public class UpdateVehicleCommandHandler : ICommandHandler<UpdateVehicleCommandRequest, bool>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _uow;

    public UpdateVehicleCommandHandler(IVehicleRepository vehicleRepository, IUnitOfWork uow)
    {
        _vehicleRepository = vehicleRepository;
        _uow = uow;
    }

    public async Task<bool> HandleAsync(UpdateVehicleCommandRequest request, CancellationToken cancellationToken)
    {
        await new UpdateVehicleCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var vehicle = await _vehicleRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.VehicleNotFound);

        var normalizedPlateNumber = request.PlateNumber.Trim().ToUpperInvariant();

        var plateExists = await _vehicleRepository.PlateNumberExistsAsync(normalizedPlateNumber, request.Id, cancellationToken);
        plateExists.IfTrueThrow(new ValidationException(ApplicationResources.PlateNumberAlreadyExistsForAnotherVehicle));

        vehicle.PlateNumber = normalizedPlateNumber;
        vehicle.VehicleType = request.VehicleType;
        vehicle.Brand = request.Brand.Trim();
        vehicle.Model = request.Model.Trim();
        vehicle.UpdatedAt = DateTime.UtcNow;

        _vehicleRepository.Update(vehicle);
        await _uow.SaveAsync(cancellationToken);

        return true;
    }
}
