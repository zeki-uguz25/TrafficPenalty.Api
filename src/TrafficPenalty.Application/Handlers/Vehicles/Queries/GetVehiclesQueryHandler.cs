using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Vehicles.Queries;

public class GetVehiclesQueryRequest : IQuery<List<GetVehiclesQueryResponse>>
{
}

public class GetVehiclesQueryResponse
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = null!;
    public VehicleType VehicleType { get; set; }
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
}

public class GetVehiclesQueryHandler : IQueryHandler<GetVehiclesQueryRequest, List<GetVehiclesQueryResponse>>
{
    private readonly IVehicleRepository _vehicleRepository;

    public GetVehiclesQueryHandler(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public Task<List<GetVehiclesQueryResponse>> HandleAsync(GetVehiclesQueryRequest request, CancellationToken cancellationToken)
    {
        return _vehicleRepository.AsQueryable()
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new GetVehiclesQueryResponse
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber,
                VehicleType = v.VehicleType,
                Brand = v.Brand,
                Model = v.Model
            })
            .ToListAsync(cancellationToken);
    }
}
