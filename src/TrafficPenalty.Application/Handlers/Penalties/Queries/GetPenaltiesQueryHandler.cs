using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Penalties.Queries;

public class GetPenaltiesQueryRequest : IQuery<List<GetPenaltiesQueryResponse>>
{
    public PenaltyStatus? Status { get; set; }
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

public class GetPenaltiesQueryHandler : IQueryHandler<GetPenaltiesQueryRequest, List<GetPenaltiesQueryResponse>>
{
    private readonly IPenaltyRepository _penaltyRepository;

    public GetPenaltiesQueryHandler(IPenaltyRepository penaltyRepository)
    {
        _penaltyRepository = penaltyRepository;
    }

    public Task<List<GetPenaltiesQueryResponse>> HandleAsync(GetPenaltiesQueryRequest request, CancellationToken cancellationToken)
    {
        var query = _penaltyRepository.AsQueryable();

        if (request.Status.HasValue)
            query = query.Where(p => p.Status == request.Status.Value);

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
            .ToListAsync(cancellationToken);
    }
}
