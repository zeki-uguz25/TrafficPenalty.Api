using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Persistence;

namespace TrafficPenalty.Infrastructure.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly AppDbContext _dbContext;

    public VehicleRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IQueryable<Vehicle> AsQueryable() => _dbContext.Vehicles.AsQueryable();

    public Task<Vehicle?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _dbContext.Vehicles.FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public Task<bool> PlateNumberExistsAsync(string plateNumber, int? excludeId, CancellationToken cancellationToken) =>
        _dbContext.Vehicles.AnyAsync(v => v.PlateNumber == plateNumber && v.Id != excludeId, cancellationToken);

    public void Add(Vehicle vehicle) => _dbContext.Vehicles.Add(vehicle);

    public void Update(Vehicle vehicle) => _dbContext.Vehicles.Update(vehicle);

    public void Remove(Vehicle vehicle) => _dbContext.Vehicles.Remove(vehicle);
}
