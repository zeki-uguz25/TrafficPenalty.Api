using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Penalties.Queries;

public class GetPenaltyDetailQueryRequest : IQuery<GetPenaltyDetailQueryResponse?>
{
    public int Id { get; set; }
}

public class GetPenaltyDetailQueryResponse
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string VehiclePlateNumber { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime PenaltyDate { get; set; }
    public string Description { get; set; } = null!;
    public string? Location { get; set; }
    public PenaltyStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<PenaltyApprovalHistoryItem> ApprovalHistories { get; set; } = [];
}

public class PenaltyApprovalHistoryItem
{
    public string ActionByUserId { get; set; } = null!;
    public string ActionByUserName { get; set; } = null!;
    public DateTime ActionDate { get; set; }
    public ApprovalActionType ActionType { get; set; }
    public string? Description { get; set; }
    public PenaltyStatus PreviousStatus { get; set; }
    public PenaltyStatus NewStatus { get; set; }
}

public class GetPenaltyDetailQueryHandler : IQueryHandler<GetPenaltyDetailQueryRequest, GetPenaltyDetailQueryResponse?>
{
    private readonly IPenaltyRepository _penaltyRepository;
    private readonly IUserRoleRepository _userRoleRepository;

    public GetPenaltyDetailQueryHandler(IPenaltyRepository penaltyRepository, IUserRoleRepository userRoleRepository)
    {
        _penaltyRepository = penaltyRepository;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<GetPenaltyDetailQueryResponse?> HandleAsync(GetPenaltyDetailQueryRequest request, CancellationToken cancellationToken)
    {
        var penalty = await _penaltyRepository.AsQueryable()
            .Where(p => p.Id == request.Id)
            .Include(p => p.Vehicle)
            .Include(p => p.ApprovalHistories)
            .FirstOrDefaultAsync(cancellationToken);

        if (penalty is null)
            return null;

        var histories = (penalty.ApprovalHistories ?? []).OrderBy(h => h.ActionDate).ToList();
        var userNames = await _userRoleRepository.GetUserNamesAsync(
            histories.Select(h => h.ActionByUserId),
            cancellationToken);

        return new GetPenaltyDetailQueryResponse
        {
            Id = penalty.Id,
            VehicleId = penalty.VehicleId,
            VehiclePlateNumber = penalty.Vehicle!.PlateNumber,
            Amount = penalty.Amount,
            PenaltyDate = penalty.PenaltyDate,
            Description = penalty.Description,
            Location = penalty.Location,
            Status = penalty.Status,
            CreatedAt = penalty.CreatedAt,
            ApprovalHistories = histories
                .Select(h => new PenaltyApprovalHistoryItem
                {
                    ActionByUserId = h.ActionByUserId,
                    ActionByUserName = userNames.GetValueOrDefault(h.ActionByUserId, h.ActionByUserId),
                    ActionDate = h.ActionDate,
                    ActionType = h.ActionType,
                    Description = h.Description,
                    PreviousStatus = h.PreviousStatus,
                    NewStatus = h.NewStatus
                })
                .ToList()
        };
    }
}
