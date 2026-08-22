using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Penalties.Commands;

public class ApprovePenaltyCommandRequestValidator : AbstractValidator<ApprovePenaltyCommandRequest>
{
    public ApprovePenaltyCommandRequestValidator()
    {
        RuleFor(x => x.PenaltyId).GreaterThan(0);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}

public class ApprovePenaltyCommandRequest : ICommand<bool>
{
    public int PenaltyId { get; set; }
    public string? Description { get; set; }
}

public class ApprovePenaltyCommandHandler : ICommandHandler<ApprovePenaltyCommandRequest, bool>
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _uow;

    public ApprovePenaltyCommandHandler(
        IPenaltyRepository penaltyRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork uow)
    {
        _penaltyRepository = penaltyRepository;
        _currentUserService = currentUserService;
        _uow = uow;
    }

    public async Task<bool> HandleAsync(ApprovePenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        await new ApprovePenaltyCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var penalty = await _penaltyRepository.GetByIdAsync(request.PenaltyId, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.PenaltyNotFound);

        var userId = _currentUserService.GetUserId();
        var history = PenaltyStatusTransitionHelper.Approve(penalty, userId, request.Description);

        (penalty.ApprovalHistories ??= []).Add(history);

        _penaltyRepository.Update(penalty);
        await _uow.SaveAsync(cancellationToken);

        return true;
    }
}
