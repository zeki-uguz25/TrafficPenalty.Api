using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Vehicles.Commands;

public class CreateVehicleCommandRequestValidator : AbstractValidator<CreateVehicleCommandRequest>
{
    public CreateVehicleCommandRequestValidator()
    {
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.VehicleType).IsInEnum();
    }
}

public class CreateVehicleCommandRequest : ICommand<int>
{
    public string PlateNumber { get; set; } = null!;
    public VehicleType VehicleType { get; set; }
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
}

public class CreateVehicleCommandHandler : ICommandHandler<CreateVehicleCommandRequest, int>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IUnitOfWork _uow;

    public CreateVehicleCommandHandler(IVehicleRepository vehicleRepository, IUnitOfWork uow)
    {
        _vehicleRepository = vehicleRepository;
        _uow = uow;
    }

    public async Task<int> HandleAsync(CreateVehicleCommandRequest request, CancellationToken cancellationToken)
    {
        await new CreateVehicleCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var normalizedPlateNumber = request.PlateNumber.Trim().ToUpperInvariant();

        var plateExists = await _vehicleRepository.PlateNumberExistsAsync(normalizedPlateNumber, null, cancellationToken);
        plateExists.IfTrueThrow(new ValidationException(ApplicationResources.PlateNumberAlreadyExists));

        var vehicle = new Vehicle
        {
            PlateNumber = normalizedPlateNumber,
            VehicleType = request.VehicleType,
            Brand = request.Brand.Trim(),
            Model = request.Model.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _vehicleRepository.Add(vehicle);
        await _uow.SaveAsync(cancellationToken);

        return vehicle.Id;
    }
}
