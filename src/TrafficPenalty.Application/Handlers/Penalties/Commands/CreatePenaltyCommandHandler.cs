using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Penalties.Commands;

public class CreatePenaltyCommandRequestValidator : AbstractValidator<CreatePenaltyCommandRequest>
{
    public CreatePenaltyCommandRequestValidator()
    {
        RuleFor(x => x.VehicleId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.PenaltyDate)
            .NotEqual(default(DateTime))
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage(ApplicationResources.PenaltyDateCannotBeInFuture);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Location).MaximumLength(300);
    }
}

public class CreatePenaltyCommandRequest : ICommand<int>
{
    public int VehicleId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PenaltyDate { get; set; }
    public string Description { get; set; } = null!;
    public string? Location { get; set; }
}

public class CreatePenaltyCommandHandler : ICommandHandler<CreatePenaltyCommandRequest, int>
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _uow;

    public CreatePenaltyCommandHandler(
        IPenaltyRepository penaltyRepository,
        IVehicleRepository vehicleRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork uow)
    {
        _penaltyRepository = penaltyRepository;
        _vehicleRepository = vehicleRepository;
        _currentUserService = currentUserService;
        _uow = uow;
    }

    public async Task<int> HandleAsync(CreatePenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        await new CreatePenaltyCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.VehicleNotFound);

        var userId = _currentUserService.GetUserId();

        // PDF: "Yeni → Yönetici Onayı → Finans Onayı → Tamamlandı"
        // Kayıt oluşur oluşmaz Yönetici Onayı aşamasına düşer.
        var penalty = new Penalty
        {
            VehicleId = vehicle.Id,
            Amount = request.Amount,
            PenaltyDate = request.PenaltyDate,
            Description = request.Description.Trim(),
            Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim(),
            Status = PenaltyStatus.YoneticiOnayinda,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _penaltyRepository.Add(penalty);
        await _uow.SaveAsync(cancellationToken);

        return penalty.Id;
    }
}
