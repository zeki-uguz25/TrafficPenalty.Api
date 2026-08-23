using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Penalties.Commands;

public class UpdatePenaltyCommandRequestValidator : AbstractValidator<UpdatePenaltyCommandRequest>
{
    public UpdatePenaltyCommandRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.PenaltyDate)
            .NotEqual(default(DateTime))
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage(ApplicationResources.PenaltyDateCannotBeInFuture);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Location).MaximumLength(300);
    }
}

public class UpdatePenaltyCommandRequest : ICommand<bool>
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime PenaltyDate { get; set; }
    public string Description { get; set; } = null!;
    public string? Location { get; set; }
}

public class UpdatePenaltyCommandHandler : ICommandHandler<UpdatePenaltyCommandRequest, bool>
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _uow;

    public UpdatePenaltyCommandHandler(
        IPenaltyRepository penaltyRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork uow)
    {
        _penaltyRepository = penaltyRepository;
        _currentUserService = currentUserService;
        _uow = uow;
    }

    public async Task<bool> HandleAsync(UpdatePenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        await new UpdatePenaltyCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var penalty = await _penaltyRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.PenaltyNotFound);

        var newLocation = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
        var newDescription = request.Description.Trim();

        var changedFields = new List<string>();
        if (penalty.Amount != request.Amount)
            changedFields.Add(string.Format(ApplicationResources.PenaltyChangeAmount, penalty.Amount.ToString("N2"), request.Amount.ToString("N2")));
        if (penalty.PenaltyDate.Date != request.PenaltyDate.Date)
            changedFields.Add(string.Format(ApplicationResources.PenaltyChangeDate, penalty.PenaltyDate.ToString("dd.MM.yyyy"), request.PenaltyDate.ToString("dd.MM.yyyy")));
        if (penalty.Location != newLocation)
            changedFields.Add(string.Format(ApplicationResources.PenaltyChangeLocation, penalty.Location, newLocation));
        if (penalty.Description != newDescription)
            changedFields.Add(ApplicationResources.PenaltyChangeDescription);

        penalty.Amount = request.Amount;
        penalty.PenaltyDate = request.PenaltyDate;
        penalty.Description = newDescription;
        penalty.Location = newLocation;
        penalty.UpdatedAt = DateTime.UtcNow;

        if (changedFields.Count > 0)
        {
            var userId = _currentUserService.GetUserId();
            var changeSummary = string.Join(" | ", changedFields);
            var history = PenaltyStatusTransitionHelper.Update(penalty, userId, changeSummary);
            (penalty.ApprovalHistories ??= []).Add(history);
        }

        _penaltyRepository.Update(penalty);
        await _uow.SaveAsync(cancellationToken);

        return true;
    }
}
