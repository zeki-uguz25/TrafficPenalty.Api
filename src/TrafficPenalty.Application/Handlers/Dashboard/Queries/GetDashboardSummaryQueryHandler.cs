using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Dashboard.Queries;

public class GetDashboardSummaryQueryRequest : IQuery<GetDashboardSummaryQueryResponse>
{
}

public class GetDashboardSummaryQueryResponse
{
    public int TotalVehicles { get; set; }
    public int PendingApprovalCount { get; set; }
    public int CompletedCount { get; set; }
    public int RejectedCount { get; set; }
}

/// <summary>
/// Ana sayfadaki özet kartları için araç ve ceza sayılarını tek sorguda toplar.
/// </summary>
public class GetDashboardSummaryQueryHandler : IQueryHandler<GetDashboardSummaryQueryRequest, GetDashboardSummaryQueryResponse>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IPenaltyRepository _penaltyRepository;

    public GetDashboardSummaryQueryHandler(IVehicleRepository vehicleRepository, IPenaltyRepository penaltyRepository)
    {
        _vehicleRepository = vehicleRepository;
        _penaltyRepository = penaltyRepository;
    }

    public async Task<GetDashboardSummaryQueryResponse> HandleAsync(GetDashboardSummaryQueryRequest request, CancellationToken cancellationToken)
    {
        var totalVehicles = await _vehicleRepository.AsQueryable().CountAsync(cancellationToken);

        var penaltyQuery = _penaltyRepository.AsQueryable();

        var pendingApprovalCount = await penaltyQuery
            .CountAsync(p => p.Status == PenaltyStatus.YoneticiOnayinda || p.Status == PenaltyStatus.FinansOnayinda, cancellationToken);

        var completedCount = await penaltyQuery
            .CountAsync(p => p.Status == PenaltyStatus.Tamamlandi, cancellationToken);

        var rejectedCount = await penaltyQuery
            .CountAsync(p => p.Status == PenaltyStatus.Reddedildi, cancellationToken);

        return new GetDashboardSummaryQueryResponse
        {
            TotalVehicles = totalVehicles,
            PendingApprovalCount = pendingApprovalCount,
            CompletedCount = completedCount,
            RejectedCount = rejectedCount
        };
    }
}
