using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Penalties.Commands;

public class RejectPenaltyCommandRequestValidator : AbstractValidator<RejectPenaltyCommandRequest>
{
    public RejectPenaltyCommandRequestValidator()
    {
        RuleFor(x => x.PenaltyId).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}

public class RejectPenaltyCommandRequest : ICommand<bool>
{
    public int PenaltyId { get; set; }
    public string Reason { get; set; } = null!;
}

public class RejectPenaltyCommandHandler : ICommandHandler<RejectPenaltyCommandRequest, bool>
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _uow;

    public RejectPenaltyCommandHandler(
        IPenaltyRepository penaltyRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork uow)
    {
        _penaltyRepository = penaltyRepository;
        _currentUserService = currentUserService;
        _uow = uow;
    }

    public async Task<bool> HandleAsync(RejectPenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        await new RejectPenaltyCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var penalty = await _penaltyRepository.GetByIdAsync(request.PenaltyId, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.PenaltyNotFound);

        var userId = _currentUserService.GetUserId();
        var history = PenaltyStatusTransitionHelper.Reject(penalty, userId, request.Reason);

        (penalty.ApprovalHistories ??= []).Add(history);

        _penaltyRepository.Update(penalty);
        await _uow.SaveAsync(cancellationToken);

        return true;
    }
}
