namespace TrafficPenalty.Application.Cqrs;

public interface IQueryHandler<in TRequest, TResponse> where TRequest : IQuery<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
