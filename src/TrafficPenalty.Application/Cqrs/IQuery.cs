namespace TrafficPenalty.Application.Cqrs;

/// <summary>
/// Veri okuyan, sistemde herhangi bir değişiklik yapmayan her istek bu arayüzü uygular.
/// </summary>
public interface IQuery<TResponse>
{
}
