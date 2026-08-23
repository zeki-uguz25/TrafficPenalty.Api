using FluentValidation;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Abstractions.Services;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Handlers.Penalties.Commands;

public class DeletePenaltyCommandRequestValidator : AbstractValidator<DeletePenaltyCommandRequest>
{
    public DeletePenaltyCommandRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

public class DeletePenaltyCommandRequest : ICommand<bool>
{
    public int Id { get; set; }
}

public class DeletePenaltyCommandHandler : ICommandHandler<DeletePenaltyCommandRequest, bool>
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly IUnitOfWork _uow;

    public DeletePenaltyCommandHandler(IPenaltyRepository penaltyRepository, IUnitOfWork uow)
    {
        _penaltyRepository = penaltyRepository;
        _uow = uow;
    }

    public async Task<bool> HandleAsync(DeletePenaltyCommandRequest request, CancellationToken cancellationToken)
    {
        await new DeletePenaltyCommandRequestValidator().ValidateAndThrowAsync(request, cancellationToken);

        var penalty = await _penaltyRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException(ApplicationResources.PenaltyNotFound);

        _penaltyRepository.Remove(penalty);
        await _uow.SaveAsync(cancellationToken);

        return true;
    }
}
