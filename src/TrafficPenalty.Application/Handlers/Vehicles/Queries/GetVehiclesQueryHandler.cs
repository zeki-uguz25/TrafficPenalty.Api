using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Common.Paging;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Vehicles.Queries;

public class GetVehiclesQueryRequest : PageRequest, IQuery<PageResult<GetVehiclesQueryResponse>>
{
    public string? PlateNumber { get; set; }
    public VehicleType? VehicleType { get; set; }
}

public class GetVehiclesQueryResponse
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = null!;
    public VehicleType VehicleType { get; set; }
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public bool HasPenalties { get; set; }
}

public class GetVehiclesQueryHandler : IQueryHandler<GetVehiclesQueryRequest, PageResult<GetVehiclesQueryResponse>>
{
    private readonly IVehicleRepository _vehicleRepository;

    public GetVehiclesQueryHandler(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public Task<PageResult<GetVehiclesQueryResponse>> HandleAsync(GetVehiclesQueryRequest request, CancellationToken cancellationToken)
    {
        var query = _vehicleRepository.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.PlateNumber))
            query = query.Where(v => v.PlateNumber.Contains(request.PlateNumber.Trim().ToUpper()));

        if (request.VehicleType.HasValue)
            query = query.Where(v => v.VehicleType == request.VehicleType.Value);

        return query
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new GetVehiclesQueryResponse
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber,
                VehicleType = v.VehicleType,
                Brand = v.Brand,
                Model = v.Model,
                HasPenalties = v.Penalties != null && v.Penalties.Any()
            })
            .ToPageResultAsync(request, cancellationToken);
    }
}
