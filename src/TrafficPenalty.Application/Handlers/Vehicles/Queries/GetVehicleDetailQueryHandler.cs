using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Application.Cqrs;
using TrafficPenalty.Domain.Enums;

namespace TrafficPenalty.Application.Handlers.Vehicles.Queries;

public class GetVehicleDetailQueryRequest : IQuery<GetVehicleDetailQueryResponse?>
{
    public int Id { get; set; }
}

public class GetVehicleDetailQueryResponse
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = null!;
    public VehicleType VehicleType { get; set; }
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class GetVehicleDetailQueryHandler : IQueryHandler<GetVehicleDetailQueryRequest, GetVehicleDetailQueryResponse?>
{
    private readonly IVehicleRepository _vehicleRepository;

    public GetVehicleDetailQueryHandler(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }

    public Task<GetVehicleDetailQueryResponse?> HandleAsync(GetVehicleDetailQueryRequest request, CancellationToken cancellationToken)
    {
        return _vehicleRepository.AsQueryable()
            .Where(v => v.Id == request.Id)
            .Select(v => new GetVehicleDetailQueryResponse
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber,
                VehicleType = v.VehicleType,
                Brand = v.Brand,
                Model = v.Model,
                CreatedAt = v.CreatedAt,
                UpdatedAt = v.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}
