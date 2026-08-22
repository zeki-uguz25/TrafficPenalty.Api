using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Penalties.Commands;

public class ReopenPenaltyCommandRequestValidator : AbstractValidator<ReopenPenaltyCommandRequest>
{
    public ReopenPenaltyCommandRequestValidator()
    {
        RuleFor(x => x.PenaltyId).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}

public class ReopenPenaltyCommandRequest : ICommand<bool>
{
    public int PenaltyId { get; set; }
    public string Reason { get; set; } = null!;
}

/// <summary>
/// Reddedilmiş ya da tamamlanmış bir kaydı, hatalı sonuçlanan bir süreci düzeltmek amacıyla
/// yalnızca Admin tarafından tekrar sürece sokar (PenaltyPermissions.Reopen ile korunur).
/// </summary>
public class ReopenPenaltyCommandHandler : ICommandHandler<ReopenPenaltyCommandRequest, bool>
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _uow;

    public ReopenPenaltyCommandHandler(
        IPenaltyRepository penaltyRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork uow)
    {
        _penaltyRepository = penaltyRepository;
        _currentUserService = currentUserService;
        _uow = uow;
    }

    public async Task<bool> HandleAsync(ReopenPenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        await new ReopenPenaltyCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var penalty = await _penaltyRepository.GetByIdAsync(request.PenaltyId, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.PenaltyNotFound);

        var adminUserId = _currentUserService.GetUserId();
        var history = PenaltyStatusTransitionHelper.Reopen(penalty, adminUserId, request.Reason);

        (penalty.ApprovalHistories ??= []).Add(history);

        _penaltyRepository.Update(penalty);
        await _uow.SaveAsync(cancellationToken);

        return true;
    }
}
