using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Common.Paging;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Penalties.Queries;

public class GetPenaltiesQueryRequest : PageRequest, IQuery<PageResult<GetPenaltiesQueryResponse>>
{
    public PenaltyStatus? Status { get; set; }
    public string? PlateNumber { get; set; }
}

public class GetPenaltiesQueryResponse
{
    public int Id { get; set; }
    public string VehiclePlateNumber { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime PenaltyDate { get; set; }
    public PenaltyStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GetPenaltiesQueryHandler : IQueryHandler<GetPenaltiesQueryRequest, PageResult<GetPenaltiesQueryResponse>>
{
    private readonly IPenaltyRepository _penaltyRepository;

    public GetPenaltiesQueryHandler(IPenaltyRepository penaltyRepository)
    {
        _penaltyRepository = penaltyRepository;
    }

    public Task<PageResult<GetPenaltiesQueryResponse>> HandleAsync(GetPenaltiesQueryRequest request, CancellationToken cancellationToken)
    {
        var query = _penaltyRepository.AsQueryable();

        if (request.Status.HasValue)
            query = query.Where(p => p.Status == request.Status.Value);

        if (!string.IsNullOrWhiteSpace(request.PlateNumber))
            query = query.Where(p => p.Vehicle!.PlateNumber.Contains(request.PlateNumber.Trim().ToUpper()));

        return query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new GetPenaltiesQueryResponse
            {
                Id = p.Id,
                VehiclePlateNumber = p.Vehicle!.PlateNumber,
                Amount = p.Amount,
                PenaltyDate = p.PenaltyDate,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            })
            .ToPageResultAsync(request, cancellationToken);
    }
}
