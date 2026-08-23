using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Common;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Vehicles.Commands;

public class DeleteVehicleCommandRequestValidator : AbstractValidator<DeleteVehicleCommandRequest>
{
    public DeleteVehicleCommandRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

public class DeleteVehicleCommandRequest : ICommand<bool>
{
    public int Id { get; set; }
}

public class DeleteVehicleCommandHandler : ICommandHandler<DeleteVehicleCommandRequest, bool>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly IUnitOfWork _uow;

    public DeleteVehicleCommandHandler(IVehicleRepository vehicleRepository, IPenaltyRepository penaltyRepository, IUnitOfWork uow)
    {
        _vehicleRepository = vehicleRepository;
        _penaltyRepository = penaltyRepository;
        _uow = uow;
    }

    public async Task<bool> HandleAsync(DeleteVehicleCommandRequest request, CancellationToken cancellationToken)
    {
        await new DeleteVehicleCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var vehicle = await _vehicleRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.VehicleNotFound);

        var hasPenalties = await _penaltyRepository.ExistsByVehicleIdAsync(request.Id, cancellationToken);
        hasPenalties.IfTrueThrow(new ValidationException(ApplicationResources.VehicleHasPenaltiesCannotDelete));

        _vehicleRepository.Remove(vehicle);
        await _uow.SaveAsync(cancellationToken);

        return true;
    }
}
