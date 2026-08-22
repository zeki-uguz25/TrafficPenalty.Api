namespace TrafficPenalty.Application.Cqrs;

/// <summary>
/// Controller'ların doğrudan Handler'lara bağımlı olmadan Command/Query gönderebilmesi için
/// kullanılan basit mediator arayüzü.
/// </summary>
public interface ISender
{
    Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default);
    Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default);
}
