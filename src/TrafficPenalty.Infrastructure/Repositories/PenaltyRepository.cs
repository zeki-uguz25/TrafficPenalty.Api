using Microsoft.EntityFrameworkCore;
using TrafficPenalty.Application.Abstractions.Repositories;
using TrafficPenalty.Domain.Entities;
using TrafficPenalty.Persistence;

namespace TrafficPenalty.Infrastructure.Repositories;

public class PenaltyRepository : IPenaltyRepository
{
    private readonly AppDbContext _dbContext;

    public PenaltyRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IQueryable<Penalty> AsQueryable() => _dbContext.Penalties.AsQueryable();

    public Task<Penalty?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _dbContext.Penalties.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Penalty?> GetByIdWithHistoryAsync(int id, CancellationToken cancellationToken) =>
        _dbContext.Penalties
            .Include(p => p.ApprovalHistories)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> ExistsByVehicleIdAsync(int vehicleId, CancellationToken cancellationToken) =>
        _dbContext.Penalties.AnyAsync(p => p.VehicleId == vehicleId, cancellationToken);

    public void Add(Penalty penalty) => _dbContext.Penalties.Add(penalty);

    public void Update(Penalty penalty) => _dbContext.Penalties.Update(penalty);

    public void Remove(Penalty penalty) => _dbContext.Penalties.Remove(penalty);
}
