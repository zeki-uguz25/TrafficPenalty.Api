using TrafficPenalty.Domain.Entities;

namespace TrafficPenalty.Application.Abstractions.Repositories;

public interface IVehicleRepository
{
    IQueryable<Vehicle> AsQueryable();
    Task<Vehicle?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> PlateNumberExistsAsync(string plateNumber, int? excludeId, CancellationToken cancellationToken);
    void Add(Vehicle vehicle);
    void Update(Vehicle vehicle);
    void Remove(Vehicle vehicle);
}
