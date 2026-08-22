namespace TrafficPenalty.Application.Cqrs;

public interface ICommandHandler<in TRequest, TResponse> where TRequest : ICommand<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
