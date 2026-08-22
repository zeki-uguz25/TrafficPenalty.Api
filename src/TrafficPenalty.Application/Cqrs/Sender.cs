using Microsoft.Extensions.DependencyInjection;
using TrafficPenalty.Application.Resources;

namespace TrafficPenalty.Application.Cqrs;

/// <summary>
/// Gönderilen Command/Query'nin tipine göre DI container'dan ilgili Handler'ı bulup çalıştırır.
/// </summary>
public class Sender : ISender
{
    private readonly IServiceProvider _serviceProvider;

    public Sender(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResponse));
        return Invoke<TResponse>(handlerType, command, cancellationToken);
    }

    public Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResponse));
        return Invoke<TResponse>(handlerType, query, cancellationToken);
    }

    private Task<TResponse> Invoke<TResponse>(Type handlerType, object request, CancellationToken cancellationToken)
    {
        var handler = _serviceProvider.GetService(handlerType)
            ?? throw new InvalidOperationException(string.Format(ApplicationResources.HandlerNotFound, request.GetType().Name));

        var method = handlerType.GetMethod(nameof(ICommandHandler<ICommand<TResponse>, TResponse>.HandleAsync))!;
        return (Task<TResponse>)method.Invoke(handler, [request, cancellationToken])!;
    }
}
