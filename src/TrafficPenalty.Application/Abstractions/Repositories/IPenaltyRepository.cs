using TrafficPenalty.Domain.Entities;

namespace TrafficPenalty.Application.Abstractions.Repositories;

public interface IPenaltyRepository
{
    IQueryable<Penalty> AsQueryable();
    Task<Penalty?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Penalty?> GetByIdWithHistoryAsync(int id, CancellationToken cancellationToken);
    void Add(Penalty penalty);
    void Update(Penalty penalty);
}
